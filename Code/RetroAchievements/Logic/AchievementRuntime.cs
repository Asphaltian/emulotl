using System.Security.Cryptography;
using System.Text;

namespace Emulotl.RetroAchievements;

public sealed class AchievementRuntime
{
	public sealed record Definition( uint Id, byte[] Hash, Trigger Trigger );

	private readonly List<Definition> _achievements = [];

	public MemrefPool Pool { get; } = new();
	public IReadOnlyList<Definition> Achievements => _achievements;
	public RichPresence RichPresence { get; private set; }
	public byte[] RichPresenceHash { get; private set; } = [];

	public Trigger Add( uint id, string definition )
	{
		Trigger trigger = DefinitionParser.ParseTrigger( definition, Pool );
		_achievements.Add( new Definition( id, HashOf( definition ), trigger ) );
		return trigger;
	}

	public void SetRichPresence( string script )
	{
		RichPresence = RichPresenceParser.Parse( script, Pool );
		RichPresenceHash = HashOf( script );
	}

	private static byte[] HashOf( string text ) => MD5.HashData( Encoding.UTF8.GetBytes( text ) );

	public void Reset()
	{
		foreach ( Definition achievement in _achievements )
		{
			if ( achievement.Trigger.IsActive )
				achievement.Trigger.Reset();
		}
		RichPresence?.Reset();
	}
}
