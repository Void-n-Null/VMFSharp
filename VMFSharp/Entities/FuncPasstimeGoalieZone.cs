// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// func_passtime_goalie_zone entity
/// </summary>
public partial class FuncPasstimeGoalieZone : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_passtime_goalie_zone";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncPasstimeGoalieZone</summary>
    public FuncPasstimeGoalieZone() { }

    /// <summary>Creates a new FuncPasstimeGoalieZone at the specified position</summary>
    public FuncPasstimeGoalieZone(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncPasstimeGoalieZone at the specified position with team</summary>
    public FuncPasstimeGoalieZone(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
