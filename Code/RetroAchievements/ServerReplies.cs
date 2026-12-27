using System.Text.Json.Serialization;

namespace Emulotl.RetroAchievements;

public record ServerReply
{
	public bool Success { get; init; } = true;
	public string Error { get; init; }
	public string Code { get; init; }

	[JsonIgnore] public bool IsRejected { get; init; }
}

public sealed record SignInReply : ServerReply
{
	public string User { get; init; }
	public string Token { get; init; }
}

public sealed record GameReply : ServerReply
{
	public uint GameId { get; init; }
	public string Title { get; init; }
	public string RichPresencePatch { get; init; }
	public SetReply[] Sets { get; init; } = [];
}

public sealed record SetReply
{
	public string Title { get; init; }
	public string Type { get; init; }
	public string ImageIconUrl { get; init; }
	public AchievementReply[] Achievements { get; init; } = [];
}

public sealed record AchievementReply
{
	public uint Id { get; init; }
	public string Title { get; init; }
	public string Description { get; init; }
	public int Flags { get; init; }
	public int Points { get; init; }
	public string MemAddr { get; init; }
	public string BadgeName { get; init; }
	public string BadgeUrl { get; init; }
	public string BadgeLockedUrl { get; init; }
}

public sealed record SessionReply : ServerReply
{
	public UnlockReply[] Unlocks { get; init; } = [];
	public UnlockReply[] HardcoreUnlocks { get; init; } = [];
}

public sealed record UnlockReply
{
	public uint Id { get; init; }
	public long When { get; init; }
}

public sealed record AwardReply : ServerReply
{
	private const string AlreadyUnlocked = "User already has";

	public uint AchievementId { get; init; }
	public uint AchievementsRemaining { get; init; } = uint.MaxValue;

	[JsonIgnore] public bool IsAccepted => Success || Error?.StartsWith( AlreadyUnlocked ) == true;
}
