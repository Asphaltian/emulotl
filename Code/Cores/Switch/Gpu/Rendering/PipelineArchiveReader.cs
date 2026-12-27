using System.IO;

namespace Emulotl.Switch;

public enum PipelineRecord : byte
{
	Shader,
	Batch,
	Compute,
	Target,
	MultisampledTarget,
	Fill,
	GeometryBatch,
	Jumps,
	SharedMemory,
	Merge,
	Feedback,
}

public sealed class PipelineArchiveReader( BinaryReader reader, ShaderCache cache, PipelineCache pipelines )
{
	private uint[] _jumps = [];
	private int _sharedMemory;
	private FeedbackLayout _feedback;

	public List<TranslatedShader> Shaders { get; } = new();
	public List<Pipeline> Pipelines { get; } = new();
	public int MergeCount { get; private set; }

	public void ReadRecord()
	{
		PipelineRecord kind = (PipelineRecord)reader.ReadByte();
		switch ( kind )
		{
			case PipelineRecord.Shader:
				ReadShader();
				break;
			case PipelineRecord.Compute:
				ReadCompute();
				break;
			case PipelineRecord.Target:
				ReadTarget( isMultisampled: false );
				break;
			case PipelineRecord.MultisampledTarget:
				ReadTarget( isMultisampled: true );
				break;
			case PipelineRecord.Fill:
				ReadFill();
				break;
			case PipelineRecord.Jumps:
				_jumps = ReadWords( reader.ReadInt32() );
				break;
			case PipelineRecord.SharedMemory:
				_sharedMemory = reader.ReadInt32();
				break;
			case PipelineRecord.Merge:
				MergeCount++;
				break;
			case PipelineRecord.Feedback:
				_feedback = cache.GetFeedback( ReadWords( FeedbackLayout.WordCount ) );
				break;
			default:
				ReadBatch( kind == PipelineRecord.GeometryBatch );
				break;
		}
	}

	private void ReadShader()
	{
		ShaderStage stage = (ShaderStage)reader.ReadByte();
		Shaders.Add( cache.Add( stage, ReadCode(), _jumps, default ) );
		_jumps = [];
	}

	private void ReadCompute()
	{
		Vector3Int size = new( reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32() );
		ComputeMemory memory = new( reader.ReadInt32(), _sharedMemory );
		pipelines.Get( cache.Add( ShaderStage.Compute, ReadCode(), _jumps, memory ), size );
		pipelines.KeepBatch();
		_jumps = [];
		_sharedMemory = 0;
	}

	private void ReadTarget( bool isMultisampled )
	{
		Pipeline pipeline = Pipelines[reader.ReadInt32()];
		ImageFormat color = (ImageFormat)reader.ReadInt32();
		ImageFormat depth = (ImageFormat)reader.ReadInt32();
		bool areLines = reader.ReadBoolean();
		pipeline.AddTarget( new PipelineTarget( color, depth, areLines, isMultisampled ? reader.ReadByte() : 1 ) );
	}

	private void ReadFill()
	{
		FillState fill = new( reader.ReadUInt32(), reader.ReadBoolean(), reader.ReadUInt32(), reader.ReadUInt32() );
		Pipelines.Add( pipelines.Get( fill ) );
		pipelines.KeepBasics();
	}

	private void ReadBatch( bool hasGeometry )
	{
		int count = reader.ReadInt32();
		for ( int i = 0; i < count; i++ )
		{
			TranslatedShader vertex = Shaders[reader.ReadInt32()];
			TranslatedShader geometry = hasGeometry ? ReadOptional() : null;
			TranslatedShader pixel = ReadOptional();
			Pipelines.Add( pipelines.Get( PipelineState.Read( reader, vertex, geometry, pixel, _feedback ) ).Pipeline );
		}

		pipelines.KeepBatch();
		_feedback = null;
	}

	private TranslatedShader ReadOptional()
	{
		int index = reader.ReadInt32();
		return index < 0 ? null : Shaders[index];
	}

	private byte[] ReadCode() => reader.ReadBytes( reader.ReadInt32() );

	private uint[] ReadWords( int count )
	{
		uint[] words = new uint[count];
		for ( int i = 0; i < count; i++ )
			words[i] = reader.ReadUInt32();
		return words;
	}
}
