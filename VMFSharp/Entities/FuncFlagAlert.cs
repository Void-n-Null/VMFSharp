// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Alerts are triggered when an enemy carrying a flag starts touching the area (or any player for an area with no team).
/// </summary>
public partial class FuncFlagAlert : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_flag_alert";

    /// <summary>
    /// Play the sound when the alert is triggered.
    /// </summary>
    public CtfOvertime Playsound { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// The amount of time between alerts being triggered (per team).
    /// </summary>
    public int AlertDelay { get; set; } = 10;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncFlagAlert</summary>
    public FuncFlagAlert() { }

    /// <summary>Creates a new FuncFlagAlert at the specified position</summary>
    public FuncFlagAlert(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncFlagAlert at the specified position with team</summary>
    public FuncFlagAlert(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "playsound", Playsound, CtfOvertime.Yes);
        WriteProperty(sb, indent, "alert_delay", AlertDelay, 10);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
