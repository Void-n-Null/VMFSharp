// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Control Point Timer Entity.
/// </summary>
public partial class TfLogicCpTimer : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_cp_timer";

    /// <summary>
    /// The team_control_point associated with this timer.
    /// </summary>
    public string? Controlpoint { get; set; }

    /// <summary>
    /// Length of the timer that runs when the control point becomes available for capture.
    /// </summary>
    public int TimerLength { get; set; } = 60;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNumber { get; set; } = Team.Blue;

    /// <summary>Creates a new TfLogicCpTimer</summary>
    public TfLogicCpTimer() { }

    /// <summary>Creates a new TfLogicCpTimer at the specified position</summary>
    public TfLogicCpTimer(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "controlpoint", Controlpoint);
        WriteProperty(sb, indent, "timer_length", TimerLength, 60);
        WriteProperty(sb, indent, "team_number", TeamNumber, Team.Blue);
    }
}
