namespace Emulotl;

public sealed class FramePacer
{
	private const double LateFrames = 3;
	private const double ReserveFrames = 3;
	private const double ShortFrames = 1;
	private const double RateLimit = 0.005;
	private const double PhaseGain = 0.1;
	private const int RefillFrames = 6;
	private const int WatchedFrames = 1800;
	private const int SpareFrames = 2;

	private readonly double _frameTime;
	private readonly int _samplesPerFrame;
	private readonly int _fewestAhead;
	private readonly int _mostAhead;
	private double _due;
	private double _lastPoll;
	private double _interval;
	private int _refill;
	private bool _isArmed = true;
	private int _watched;
	private int _shortestLead = int.MaxValue;

	public int FramesAhead { get; private set; }
	public bool IsRefilling => _refill > 0;

	public FramePacer( SystemProfile profile )
	{
		_frameTime = 1 / profile.NativeFps;
		_samplesPerFrame = profile.AudioSamplesPerFrame;
		_fewestAhead = profile.FramesAhead;
		_mostAhead = profile.MostFramesAhead;
		FramesAhead = _fewestAhead;
	}

	public void Reset()
	{
		_due = 0;
		_lastPoll = 0;
		_interval = 0;
		_refill = 0;
		_isArmed = true;
	}

	public bool IsDue( double now )
	{
		_interval = _lastPoll > 0 ? Math.Min( now - _lastPoll, _frameTime ) : 0;
		_lastPoll = now;
		return _due <= 0 || now + _interval * 0.5 >= _due;
	}

	public void Advance( double now, int queuedSamples, int lead )
	{
		double error = now + _interval * 0.5 - _due;
		if ( _due <= 0 || error > _frameTime * LateFrames )
		{
			_due = now + _frameTime;
			return;
		}

		WatchLead( error < Math.Max( _interval, _frameTime / 2 ) ? lead : -1 );
		double reserve = (double)queuedSamples / _samplesPerFrame / ReserveFrames - 1;
		_due += _frameTime * (1 + Math.Clamp( reserve, -1, 1 ) * RateLimit);
		if ( error < _interval )
			_due += (error - _interval * 0.5) * PhaseGain;
	}

	private void WatchLead( int lead )
	{
		_shortestLead = Math.Min( _shortestLead, lead );
		bool isLate = _shortestLead < 0 && FramesAhead < _mostAhead;
		if ( !isLate && ++_watched < WatchedFrames )
			return;

		if ( isLate )
			FramesAhead++;
		else if ( _shortestLead >= SpareFrames && FramesAhead > _fewestAhead )
			FramesAhead--;
		_watched = 0;
		_shortestLead = int.MaxValue;
	}

	public void WatchReserve( int queuedSamples )
	{
		double reserve = (double)queuedSamples / _samplesPerFrame;
		if ( reserve >= ReserveFrames )
			_refill = 0;
		if ( reserve >= ShortFrames )
		{
			_isArmed = true;
			return;
		}

		if ( !_isArmed )
			return;

		_isArmed = false;
		_refill = RefillFrames;
	}

	public void CountRefill() => _refill--;
}
