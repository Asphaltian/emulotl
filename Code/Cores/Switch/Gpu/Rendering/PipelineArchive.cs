using System.IO;

namespace Emulotl.Switch;

public sealed class PipelineArchive( BaseFileSystem files, string path )
{
	private const uint Version = 1;

	private readonly Dictionary<TranslatedShader, int> _shaders = new();
	private readonly Dictionary<Pipeline, int> _pipelines = new();
	private int _pipelineCount;
	private bool _hasFile;

	public int MergeCount { get; private set; }

	public bool TryLoad( ShaderCache cache, PipelineCache pipelines )
	{
		if ( !files.FileExists( path ) )
			return true;

		using Stream stream = files.OpenRead( path );
		using BinaryReader source = new( stream );
		PipelineArchiveReader reader = new( source, cache, pipelines );
		try
		{
			if ( source.ReadUInt32() != Version )
				return true;

			while ( stream.Position < stream.Length )
				reader.ReadRecord();
		}
		catch ( Exception ex ) when ( ex is EndOfStreamException or ArgumentOutOfRangeException )
		{
			EmuLog.Write( LogCategory.Video, LogLevel.Error, $"{path} is damaged: {ex.Message}" );
			return false;
		}

		for ( int i = 0; i < reader.Shaders.Count; i++ )
			_shaders[reader.Shaders[i]] = i;
		for ( int i = 0; i < reader.Pipelines.Count; i++ )
			_pipelines[reader.Pipelines[i]] = i;
		_pipelineCount = reader.Pipelines.Count;
		MergeCount = reader.MergeCount;
		_hasFile = true;
		return true;
	}

	public void Write( List<ShaderProgram[]> batches )
	{
		using MemoryStream stream = new();
		using BinaryWriter writer = new( stream );
		writer.Write( Version );
		foreach ( ShaderProgram[] batch in batches )
		{
			Pipeline[] pipelines = batch.SelectMany( program => program.Pipelines ).ToArray();
			Add( writer, pipelines );
			foreach ( Pipeline pipeline in pipelines.Where( pipeline => pipeline.IsStored ) )
			{
				foreach ( PipelineTarget target in pipeline.Targets )
					Add( writer, pipeline, target );
			}
		}

		files.Save( path, stream.ToArray() );
		_hasFile = true;
	}

	public void Add( Pipeline[] pipelines )
	{
		if ( pipelines.Length == 0 )
			return;

		using Stream stream = files.OpenForWriting( path, _hasFile ? FileMode.Append : FileMode.Create );
		using BinaryWriter writer = new( stream );
		if ( !_hasFile )
			writer.Write( Version );
		_hasFile = true;
		Add( writer, pipelines );
	}

	private void Add( BinaryWriter writer, Pipeline[] pipelines )
	{
		foreach ( Pipeline pipeline in pipelines )
		{
			if ( pipeline.Program.Source is not null )
				AddCompute( writer, pipeline.Program );
			else if ( pipeline.Fill is { } fill )
				AddFill( writer, pipeline, fill );
		}

		foreach ( IGrouping<FeedbackLayout, Pipeline> group in pipelines.Where( pipeline => pipeline.State is not null ).GroupBy( pipeline => pipeline.State.Feedback ) )
			AddBatch( writer, group.Key, group.ToArray() );
	}

	private void AddBatch( BinaryWriter writer, FeedbackLayout feedback, Pipeline[] pipelines )
	{
		foreach ( Pipeline pipeline in pipelines )
		{
			AddShader( writer, pipeline.State.Vertex );
			if ( pipeline.State.Geometry is not null )
				AddShader( writer, pipeline.State.Geometry );
			if ( pipeline.State.Pixel is not null )
				AddShader( writer, pipeline.State.Pixel );
		}

		if ( feedback is not null )
		{
			writer.Write( (byte)PipelineRecord.Feedback );
			foreach ( uint word in feedback.Words )
				writer.Write( word );
		}

		bool hasGeometry = pipelines.Any( pipeline => pipeline.State.Geometry is not null );
		writer.Write( (byte)(hasGeometry ? PipelineRecord.GeometryBatch : PipelineRecord.Batch) );
		writer.Write( pipelines.Length );
		foreach ( Pipeline pipeline in pipelines )
		{
			writer.Write( _shaders[pipeline.State.Vertex] );
			if ( hasGeometry )
				writer.Write( GetIndex( pipeline.State.Geometry ) );
			writer.Write( GetIndex( pipeline.State.Pixel ) );
			pipeline.State.Write( writer );
			_pipelines[pipeline] = _pipelineCount++;
		}
	}

	private int GetIndex( TranslatedShader shader ) => shader is null ? -1 : _shaders[shader];

	public void AddMerges( int count )
	{
		if ( count == 0 )
			return;

		byte[] records = new byte[count];
		Array.Fill( records, (byte)PipelineRecord.Merge );
		using Stream stream = files.OpenForWriting( path, FileMode.Append );
		stream.Write( records );
	}

	public void Add( PipelineVariant[] variants )
	{
		if ( variants.Length == 0 )
			return;

		using Stream stream = files.OpenForWriting( path, FileMode.Append );
		using BinaryWriter writer = new( stream );
		Add( writer, variants.Select( variant => variant.Pipeline ).Where( pipeline => pipeline.Fill is not null && !_pipelines.ContainsKey( pipeline ) ).Distinct().ToArray() );
		foreach ( (Pipeline pipeline, PipelineTarget target) in variants )
		{
			if ( pipeline.IsStored && !pipeline.Program.IsCompute )
				Add( writer, pipeline, target );
		}
	}

	private void Add( BinaryWriter writer, Pipeline pipeline, PipelineTarget target )
	{
		writer.Write( (byte)(target.Samples == 1 ? PipelineRecord.Target : PipelineRecord.MultisampledTarget) );
		writer.Write( _pipelines[pipeline] );
		writer.Write( (int)target.Color );
		writer.Write( (int)target.Depth );
		writer.Write( target.AreLines );
		if ( target.Samples > 1 )
			writer.Write( (byte)target.Samples );
	}

	private void AddFill( BinaryWriter writer, Pipeline pipeline, in FillState fill )
	{
		writer.Write( (byte)PipelineRecord.Fill );
		writer.Write( fill.ColorMask );
		writer.Write( fill.HasDepth );
		writer.Write( fill.StencilMask );
		writer.Write( fill.StencilValue );
		_pipelines[pipeline] = _pipelineCount++;
	}

	private static void AddCompute( BinaryWriter writer, ShaderProgram program )
	{
		AddJumps( writer, program.Source );
		if ( program.Source.Memory.Shared > 0 )
		{
			writer.Write( (byte)PipelineRecord.SharedMemory );
			writer.Write( program.Source.Memory.Shared );
		}

		writer.Write( (byte)PipelineRecord.Compute );
		writer.Write( program.Size.x );
		writer.Write( program.Size.y );
		writer.Write( program.Size.z );
		writer.Write( program.Source.Memory.Local );
		writer.Write( program.Source.Code.Length );
		writer.Write( program.Source.Code );
	}

	private static void AddJumps( BinaryWriter writer, TranslatedShader shader )
	{
		if ( shader.Jumps.Length == 0 )
			return;

		writer.Write( (byte)PipelineRecord.Jumps );
		writer.Write( shader.Jumps.Length );
		foreach ( uint jump in shader.Jumps )
			writer.Write( jump );
	}

	private void AddShader( BinaryWriter writer, TranslatedShader shader )
	{
		if ( !_shaders.TryAdd( shader, _shaders.Count ) )
			return;

		AddJumps( writer, shader );
		writer.Write( (byte)PipelineRecord.Shader );
		writer.Write( (byte)shader.Stage );
		writer.Write( shader.Code.Length );
		writer.Write( shader.Code );
	}
}
