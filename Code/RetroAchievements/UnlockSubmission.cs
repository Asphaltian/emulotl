using System.Threading.Tasks;

namespace Emulotl.RetroAchievements;

public static class UnlockSubmission
{
	private const int LongestDelay = 120;
	private const int MostDoublings = 6;

	public static async Task<AwardReply> SendAsync( AchievementAccount account, Achievement achievement, string hash )
	{
		for ( int failures = 0; ; failures++ )
		{
			if ( failures > 1 )
				await GameTask.DelayRealtimeSeconds( DelayAfter( failures ) );

			int age = failures == 0 ? 0 : (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - achievement.UnlockTime.Value);
			AwardReply reply = await AchievementServer.SendAsync<AwardReply>( ServerRequest.Award( account, achievement.Id, hash, age ) );
			achievement.IsWaitingForServer = !reply.IsAccepted && !reply.IsRejected;
			if ( !achievement.IsWaitingForServer )
				return reply;
		}
	}

	private static int DelayAfter( int failures )
	{
		int doublings = failures - 2;
		return doublings > MostDoublings ? LongestDelay : 1 << doublings;
	}
}
