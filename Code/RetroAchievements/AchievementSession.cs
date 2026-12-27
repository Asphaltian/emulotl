using System.Threading.Tasks;

namespace Emulotl.RetroAchievements;

public enum AchievementSessionState
{
	SignedOut,
	Loading,
	Unreachable,
	Unrecognized,
	Ready
}

public sealed class AchievementSession( GameEntry rom, Func<System.IO.Stream, string> readHash, IAchievementMemory memory )
{
	private const string NotFound = "not_found";
	private const float FirstPingSeconds = 30f;
	private const float PingSeconds = 120f;
	private const float ProgressSeconds = 2f;

	private readonly List<Achievement> _challenges = [];
	private volatile AchievementGame _game;
	private Task _loading;
	private string _hash;
	private RealTimeUntil _nextPing;
	private RealTimeUntil _progressEnds;
	private Achievement _progress;
	private int _pingedFrames;

	public AchievementSessionState State { get; private set; }
	public AchievementGame Game => _game;
	public Queue<AchievementNotice> Notices { get; } = new();
	public IReadOnlyList<Achievement> Challenges => _challenges;
	public Achievement Progress => _progressEnds ? null : _progress;
	public string ProgressText { get; private set; }

	public Task LoadAsync()
	{
		if ( State is AchievementSessionState.SignedOut or AchievementSessionState.Unreachable )
			_loading = ConnectAsync();
		return _loading;
	}

	private async Task ConnectAsync()
	{
		State = AchievementSessionState.Loading;
		try
		{
			State = await FindGameAsync();
		}
		catch ( Exception ex )
		{
			Log.Warning( $"[Emulotl] The achievements of {rom.Path} failed to load: {ex.Message}" );
			State = AchievementSessionState.Unreachable;
		}
	}

	private async Task<AchievementSessionState> FindGameAsync()
	{
		if ( AchievementAccount.Current == null )
			return AchievementSessionState.SignedOut;

		_hash ??= await GameTask.RunInThreadAsync( ReadHash );
		if ( _hash == null )
			return AchievementSessionState.Unrecognized;

		SignInResult result = await AchievementAccount.SignInAsync();
		if ( result != SignInResult.SignedIn )
			return result == SignInResult.Unreachable ? AchievementSessionState.Unreachable : AchievementSessionState.SignedOut;

		GameReply game = await AchievementServer.SendAsync<GameReply>( ServerRequest.Game( AchievementAccount.Current, _hash ) );
		if ( game.Code == NotFound || game.Success && game.GameId == 0 )
			return AchievementSessionState.Unrecognized;

		return game.Success ? await StartAsync( game ) : AchievementSessionState.Unreachable;
	}

	private string ReadHash()
	{
		using System.IO.Stream stream = rom.FileSystem.OpenRead( rom.Path );
		return readHash( stream );
	}

	private async Task<AchievementSessionState> StartAsync( GameReply reply )
	{
		SessionReply session = await AchievementServer.SendAsync<SessionReply>( ServerRequest.Session( AchievementAccount.Current, reply.GameId, _hash ) );
		if ( !session.Success )
			return AchievementSessionState.Unreachable;

		_game = await GameTask.RunInThreadAsync( () => CreateGame( reply, session ) );
		_nextPing = FirstPingSeconds;
		return AchievementSessionState.Ready;
	}

	private AchievementGame CreateGame( GameReply reply, SessionReply session )
	{
		AchievementGame game = new( reply, session );
		game.Start( memory );
		return game;
	}

	public void Evaluate() => _game?.Evaluate( memory );

	public void Reset() => _game?.Reset();

	public byte[] SaveProgress() => _game?.SaveProgress();

	public void LoadProgress( byte[] progress ) => _game?.LoadProgress( progress );

	public void Update()
	{
		if ( _game is not { } game )
			return;

		while ( game.Events.TryDequeue( out AchievementEvent change ) )
			Handle( change );
		FindChallenges( game.Achievements );
		if ( _nextPing )
			Ping( game );
	}

	private void Handle( AchievementEvent change )
	{
		switch ( change.Type )
		{
			case AchievementEventType.Unlocked:
				Unlock( change.Achievement );
				break;
			case AchievementEventType.ProgressShown:
				_progress = change.Achievement;
				_progressEnds = ProgressSeconds;
				ProgressText = _progress.DescribeProgress();
				break;
			case AchievementEventType.ProgressHidden:
				_progress = null;
				break;
		}
	}

	private void Unlock( Achievement achievement )
	{
		achievement.UnlockTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if ( achievement.IsWarning )
		{
			Notices.Enqueue( new AchievementNotice( achievement.Badge, achievement.Title, achievement.Description ) );
			return;
		}

		Notify( achievement.Badge, "achievements.unlocked", achievement.Title );
		_ = SubmitAsync( achievement );
	}

	private async Task SubmitAsync( Achievement achievement )
	{
		AwardReply reply = await UnlockSubmission.SendAsync( AchievementAccount.Current, achievement, _hash );
		if ( reply.IsRejected && !reply.IsAccepted )
		{
			Log.Warning( $"[Emulotl] RetroAchievements refused achievement {achievement.Id}: {reply.Error}" );
			Notify( achievement.Badge, "achievements.refused", achievement.Title );
		}
		else if ( reply.AchievementId == achievement.Id && reply.AchievementsRemaining == 0 )
		{
			Complete( achievement );
		}
	}

	private void Complete( Achievement achievement )
	{
		foreach ( AchievementSet set in _game.Sets )
		{
			if ( set.IsCompleted || !set.Achievements.Contains( achievement ) )
				continue;

			set.IsCompleted = true;
			Notify( set.Icon, "achievements.completed", set.Title );
		}
	}

	private void Notify( string badge, string phrase, string text ) => Notices.Enqueue( new AchievementNotice( badge, Sandbox.Game.Language.GetPhrase( phrase ), text ) );

	private void FindChallenges( IReadOnlyList<Achievement> achievements )
	{
		for ( int i = 0; i < achievements.Count; i++ )
		{
			Achievement achievement = achievements[i];
			if ( achievement.IsChallenge != _challenges.Contains( achievement ) && !_challenges.Remove( achievement ) )
				_challenges.Add( achievement );
		}
	}

	private void Ping( AchievementGame game )
	{
		_nextPing = PingSeconds;
		if ( game.Frames == _pingedFrames )
			return;

		_pingedFrames = game.Frames;
		_ = AchievementServer.SendAsync<ServerReply>( ServerRequest.Ping( AchievementAccount.Current, game.Id, _hash, game.DescribeActivity() ) );
	}
}
