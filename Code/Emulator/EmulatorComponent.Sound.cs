namespace Emulotl;

public sealed partial class EmulatorComponent
{
	private const int AudioPrefillFrames = 4;
	private const int AudioHighWaterFrames = 6;

	private SoundStream _audioStream;
	private SoundHandle _soundHandle;

	private float SoundVolume => _paused ? 0f : GamePreferences.GameVolume / (float)GamePreferences.MaxVolume;

	private void StopAudioStream()
	{
		if ( _soundHandle is { IsValid: true } )
			_soundHandle.Volume = 0;
		_audioStream?.Dispose();
		_audioStream = null;
	}

	private void StartAudioStream()
	{
		try
		{
			InitAudioStream();
		}
		catch ( Exception ex )
		{
			_audioStream = null;
			EmuLog.Write( LogCategory.Audio, LogLevel.Error, $"Audio stream failed: {ex.Message}" );
		}
	}

	private void InitAudioStream()
	{
		StopAudioStream();

		int sampleRate = Profile.AudioSampleRate;
		int channels = Profile.AudioChannels;
		int samplesPerFrame = Profile.AudioSamplesPerFrame;

		_audioStream = new SoundStream( sampleRate, channels );
		_audioStream.WriteData( new short[samplesPerFrame * channels * AudioPrefillFrames] );
		_soundHandle = _audioStream.Play( volume: SoundVolume );
		_soundHandle.SpacialBlend = 0f;
		_soundHandle.OcclusionEnabled = false;
		_soundHandle.DistanceAttenuation = false;
		_soundHandle.AirAbsorption = false;
		_soundHandle.Stop( float.MaxValue );
	}

	private void RestoreAudioStreamIfNeeded()
	{
		if ( _audioStream == null || _soundHandle is { IsValid: true } )
			return;

		StartAudioStream();
	}
}
