// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Influence bots to avoid this region by increasing the pathfinding cost within it.
/// </summary>
public partial class FuncNavAvoid : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_nav_avoid";

    /// <summary>
    /// A space delimited list of tags. A tag is a label with no spaces. If a TFBot has at least one matching tag, it will pay attention to this entity. Tags that are automatically set on TFBots include bomb_carrier, common, mission_sniper, mission_spy, mission_sentry_buster, or any class name.
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Which team will avoid this region
    /// </summary>
    public Team_2 Team { get; set; } = Team_2.Everyone;

    /// <summary>
    /// Start Disabled
    /// </summary>
    public CtfOvertime StartDisabled { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new FuncNavAvoid</summary>
    public FuncNavAvoid() { }

    /// <summary>Creates a new FuncNavAvoid at the specified position</summary>
    public FuncNavAvoid(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncNavAvoid at the specified position with team</summary>
    public FuncNavAvoid(Vector3 origin, Team_2 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "tags", Tags);
        WriteProperty(sb, indent, "team", Team, Team_2.Everyone);
        WriteProperty(sb, indent, "start_disabled", StartDisabled, CtfOvertime.No);
    }
}
