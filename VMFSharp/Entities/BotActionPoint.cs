// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A potential destination for a bot
/// </summary>
public partial class BotActionPoint : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_action_point";

    /// <summary>
    /// The next Action Point to approach after performing this one.
    /// </summary>
    public string? NextActionPoint { get; set; }

    /// <summary>
    /// The distance to get within when approaching this Action Point before the bot says it has reached it.
    /// </summary>
    public float DesiredDistance { get; set; } = 5f;

    /// <summary>
    /// How long the bot should stay at this action point (while perform any commands if applicable).
    /// </summary>
    public float StayTime { get; set; } = 0f;

    /// <summary>
    /// Command to give to the bot when it gets within range of this Action Point.
    /// </summary>
    public Command Command { get; set; } = Command.Taunt;

    /// <summary>Creates a new BotActionPoint</summary>
    public BotActionPoint() { }

    /// <summary>Creates a new BotActionPoint at the specified position</summary>
    public BotActionPoint(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "next_action_point", NextActionPoint);
        WriteProperty(sb, indent, "desired_distance", DesiredDistance, 5f);
        WriteProperty(sb, indent, "stay_time", StayTime, 0f);
        WriteProperty(sb, indent, "command", Command);
    }
}
