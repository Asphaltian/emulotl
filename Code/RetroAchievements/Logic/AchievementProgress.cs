using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Emulotl.RetroAchievements;

public static class AchievementProgress
{
	private const uint Marker = 0x0A504152;
	private const uint MemrefChunk = 0x4645524D;
	private const uint VariableChunk = 0x53524156;
	private const uint AchievementChunk = 0x56484341;
	private const uint RichPresenceChunk = 0x48434952;
	private const uint DoneChunk = 0x454E4F44;

	private const int HashSize = 16;
	private const int ChunkHeaderSize = 8;
	private const int MemrefEntrySize = 16;

	private const uint ChangedFlag = 0x00010000;
	private const uint HasConditionsFlag = 0x01000000;
	private const uint ResultMask = 0x00000003;
	private const uint FirstIsIndirectFlag = 0x00010000;
	private const uint FirstChangedFlag = 0x00020000;
	private const uint SecondIsIndirectFlag = 0x00100000;
	private const uint SecondChangedFlag = 0x00200000;

	public static byte[] Save( AchievementRuntime runtime )
	{
		using MemoryStream stream = new();
		using BinaryWriter writer = new( stream );
		writer.Write( Marker );
		WriteMemrefs( writer, runtime.Pool.Memrefs );
		if ( runtime.RichPresence is { Variables.Count: > 0 } )
			WriteVariables( writer, runtime.RichPresence.Variables );

		foreach ( AchievementRuntime.Definition achievement in runtime.Achievements )
		{
			if ( achievement.Trigger.IsActive )
				WriteAchievement( writer, achievement );
		}

		if ( runtime.RichPresence is { HasTriggers: true } )
			WriteRichPresence( writer, runtime );

		writer.Write( DoneChunk );
		writer.Write( HashSize );
		writer.Write( MD5.HashData( stream.GetBuffer().AsSpan( 0, (int)stream.Length ) ) );
		return stream.ToArray();
	}

	private static void WriteChunk( BinaryWriter writer, uint id, Action write )
	{
		writer.Write( id );
		writer.Write( 0 );
		long start = writer.BaseStream.Position;
		write();
		long end = writer.BaseStream.Position;
		writer.BaseStream.Position = start - sizeof( int );
		writer.Write( (int)(end - start) );
		writer.BaseStream.Position = end;
	}

	private static void WriteMemrefs( BinaryWriter writer, IReadOnlyList<Memref> memrefs )
	{
		if ( memrefs.Count == 0 )
			return;

		WriteChunk( writer, MemrefChunk, () =>
		{
			foreach ( Memref memref in memrefs )
			{
				writer.Write( memref.Address );
				writer.Write( (uint)memref.Size | (memref.HasChanged ? ChangedFlag : 0) );
				WriteValue( writer, memref );
			}
		} );
	}

	private static void WriteValue( BinaryWriter writer, Memref memref )
	{
		writer.Write( memref.Value );
		writer.Write( memref.Prior );
	}

	private static void WriteVariables( BinaryWriter writer, IReadOnlyList<Variable> variables )
	{
		WriteChunk( writer, VariableChunk, () =>
		{
			writer.Write( variables.Count );
			foreach ( Variable variable in variables )
			{
				ConditionSet clause = variable.FirstClause;
				bool hasConditions = clause.HasPause || clause.Conditions.Any( x => x.RequiredHits != 0 );
				writer.Write( HashOf( variable.Name ) );
				writer.Write( (hasConditions ? HasConditionsFlag : 0) | (variable.HasChanged ? ChangedFlag : 0) );
				WriteValue( writer, variable );
				if ( hasConditions )
					WriteConditions( writer, clause );
			}
		} );
	}

	private static uint HashOf( string name )
	{
		uint hash = 5381;
		foreach ( byte character in Encoding.UTF8.GetBytes( name ) )
			hash = hash * 33 + (uint)(sbyte)character;
		return hash;
	}

	private static void WriteAchievement( BinaryWriter writer, AchievementRuntime.Definition achievement )
	{
		WriteChunk( writer, AchievementChunk, () =>
		{
			writer.Write( achievement.Id );
			writer.Write( achievement.Hash );
			WriteTrigger( writer, achievement.Trigger );
		} );
	}

	private static void WriteRichPresence( BinaryWriter writer, AchievementRuntime runtime )
	{
		WriteChunk( writer, RichPresenceChunk, () =>
		{
			writer.Write( runtime.RichPresenceHash );
			foreach ( Trigger trigger in runtime.RichPresence.Triggers )
				WriteTrigger( writer, trigger );
		} );
	}

	private static void WriteTrigger( BinaryWriter writer, Trigger trigger )
	{
		writer.Write( (uint)trigger.State );
		writer.Write( trigger.MeasuredValue );
		foreach ( ConditionSet set in trigger.ConditionSets )
			WriteConditions( writer, set );
	}

	private static void WriteConditions( BinaryWriter writer, ConditionSet set )
	{
		writer.Write( set.IsPaused ? 1 : 0 );
		foreach ( Condition condition in set.Conditions )
		{
			uint flags = condition.Result;
			if ( condition.First.IsIndirect )
				flags |= FirstIsIndirectFlag | (condition.First.HasChanged ? FirstChangedFlag : 0);
			if ( condition.Second.IsIndirect )
				flags |= SecondIsIndirectFlag | (condition.Second.HasChanged ? SecondChangedFlag : 0);

			writer.Write( condition.Hits );
			writer.Write( flags );
			if ( condition.First.IsIndirect )
				WriteValue( writer, condition.First.Memref );
			if ( condition.Second.IsIndirect )
				WriteValue( writer, condition.Second.Memref );
		}
	}

	public static void Load( AchievementRuntime runtime, byte[] data )
	{
		if ( !IsIntact( data ) )
		{
			runtime.Reset();
			return;
		}

		Dictionary<uint, AchievementRuntime.Definition> missing = runtime.Achievements
			.Where( x => x.Trigger.IsActive )
			.ToDictionary( x => x.Id );
		bool hasTriggers = false;

		using BinaryReader reader = new( new MemoryStream( data ) );
		reader.ReadUInt32();
		for ( uint chunk = reader.ReadUInt32(); chunk != DoneChunk; chunk = reader.ReadUInt32() )
		{
			int size = reader.ReadInt32();
			long end = reader.BaseStream.Position + size;
			switch ( chunk )
			{
				case MemrefChunk:
					ReadMemrefs( reader, size / MemrefEntrySize, runtime.Pool );
					break;
				case VariableChunk:
					ReadVariables( reader, runtime.RichPresence?.Variables ?? [] );
					break;
				case AchievementChunk:
					ReadAchievement( reader, missing );
					break;
				case RichPresenceChunk:
					hasTriggers = ReadRichPresence( reader, runtime );
					break;
			}
			reader.BaseStream.Position = end;
		}

		foreach ( AchievementRuntime.Definition achievement in missing.Values )
			achievement.Trigger.Reset();
		if ( !hasTriggers )
			runtime.RichPresence?.ResetTriggers();
	}

	private static bool IsIntact( byte[] data )
	{
		int hashStart = data.Length - HashSize;
		return hashStart >= sizeof( uint ) + ChunkHeaderSize
			&& BitConverter.ToUInt32( data, 0 ) == Marker
			&& MD5.HashData( data.AsSpan( 0, hashStart ) ).AsSpan().SequenceEqual( data.AsSpan( hashStart ) );
	}

	private static void ReadMemrefs( BinaryReader reader, int count, MemrefPool pool )
	{
		for ( int i = 0; i < count; i++ )
		{
			uint address = reader.ReadUInt32();
			uint flags = reader.ReadUInt32();
			uint value = reader.ReadUInt32();
			uint prior = reader.ReadUInt32();
			pool.Find( address, (MemorySize)(byte)flags )?.Restore( value, prior, (flags & ChangedFlag) != 0 );
		}
		pool.RestoreModified();
	}

	private static void ReadVariables( BinaryReader reader, IReadOnlyList<Variable> variables )
	{
		List<Variable> missing = [.. variables];
		int count = reader.ReadInt32();
		for ( int i = 0; i < count; i++ )
		{
			uint hash = reader.ReadUInt32();
			Variable variable = missing.Find( x => HashOf( x.Name ) == hash );
			if ( variable == null )
				break;

			missing.Remove( variable );
			ReadVariable( reader, variable );
		}

		foreach ( Variable variable in missing )
			variable.Reset();
	}

	private static void ReadVariable( BinaryReader reader, Variable variable )
	{
		uint flags = reader.ReadUInt32();
		uint value = reader.ReadUInt32();
		uint prior = reader.ReadUInt32();
		variable.Restore( value, prior, (flags & ChangedFlag) != 0 );
		if ( (flags & HasConditionsFlag) != 0 )
			ReadConditions( reader, variable.FirstClause );
		else
			variable.FirstClause.ResetHits();
	}

	private static void ReadAchievement( BinaryReader reader, Dictionary<uint, AchievementRuntime.Definition> missing )
	{
		uint id = reader.ReadUInt32();
		if ( !missing.TryGetValue( id, out AchievementRuntime.Definition achievement ) )
			return;

		if ( !reader.ReadBytes( HashSize ).AsSpan().SequenceEqual( achievement.Hash ) )
			return;

		missing.Remove( id );
		ReadTrigger( reader, achievement.Trigger );
	}

	private static bool ReadRichPresence( BinaryReader reader, AchievementRuntime runtime )
	{
		if ( !reader.ReadBytes( HashSize ).AsSpan().SequenceEqual( runtime.RichPresenceHash ) )
			return false;

		foreach ( Trigger trigger in runtime.RichPresence.Triggers )
			ReadTrigger( reader, trigger );
		return true;
	}

	private static void ReadTrigger( BinaryReader reader, Trigger trigger )
	{
		trigger.State = (TriggerState)reader.ReadUInt32();
		trigger.MeasuredValue = reader.ReadUInt32();
		foreach ( ConditionSet set in trigger.ConditionSets )
			ReadConditions( reader, set );
	}

	private static void ReadConditions( BinaryReader reader, ConditionSet set )
	{
		set.IsPaused = reader.ReadUInt32() != 0;
		foreach ( Condition condition in set.Conditions )
		{
			condition.Hits = reader.ReadUInt32();
			uint flags = reader.ReadUInt32();
			condition.Result = (byte)(flags & ResultMask);
			if ( (flags & FirstIsIndirectFlag) != 0 )
				condition.First.Memref.Restore( reader.ReadUInt32(), reader.ReadUInt32(), (flags & FirstChangedFlag) != 0 );
			if ( (flags & SecondIsIndirectFlag) != 0 )
				condition.Second.Memref.Restore( reader.ReadUInt32(), reader.ReadUInt32(), (flags & SecondChangedFlag) != 0 );
		}
	}
}
