// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF flag detection zone.
/// </summary>
public partial class FuncFlagdetectionzone : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_flagdetectionzone";

    /// <summary>
    /// Trigger bomb alarm.
    /// </summary>
    public CtfOvertime Alarm { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncFlagdetectionzone</summary>
    public FuncFlagdetectionzone() { }

    /// <summary>Creates a new FuncFlagdetectionzone at the specified position</summary>
    public FuncFlagdetectionzone(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncFlagdetectionzone at the specified position with team</summary>
    public FuncFlagdetectionzone(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "alarm", Alarm, CtfOvertime.No);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
