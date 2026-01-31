// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that spawns a TFBot and relays events to/from it
/// </summary>
public partial class BotProxy : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_proxy";

    /// <summary>
    /// The bot's player name
    /// </summary>
    public string? BotName { get; set; } = "TFBot";

    /// <summary>
    /// Team
    /// </summary>
    public Team_6 Team { get; set; } = Team_6.Any;

    /// <summary>
    /// Class
    /// </summary>
    public TFClass_7 Class { get; set; } = TFClass_7.Any;

    /// <summary>
    /// Spawn this bot when the round starts
    /// </summary>
    public CtfOvertime SpawnOnStart { get; set; } = CtfOvertime.No;

    /// <summary>
    /// If nonzero, respawn this bot N seconds after it dies
    /// </summary>
    public float RespawnInterval { get; set; } = 0f;

    /// <summary>
    /// Put the name of a bot_action_point here to tell the bot to move to it when it spawns in.
    /// </summary>
    public string? ActionPoint { get; set; }

    /// <summary>Creates a new BotProxy</summary>
    public BotProxy() { }

    /// <summary>Creates a new BotProxy at the specified position</summary>
    public BotProxy(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotProxy at the specified position with team</summary>
    public BotProxy(Vector3 origin, Team_6 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "bot_name", BotName);
        WriteProperty(sb, indent, "team", Team, Team_6.Any);
        WriteProperty(sb, indent, "class", Class, TFClass_7.Any);
        WriteProperty(sb, indent, "spawn_on_start", SpawnOnStart, CtfOvertime.No);
        WriteProperty(sb, indent, "respawn_interval", RespawnInterval, 0f);
        WriteProperty(sb, indent, "action_point", ActionPoint);
    }
}
