// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Achievement area.
/// </summary>
public partial class FuncAchievement : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_achievement";

    /// <summary>
    /// ID number for this zone (multiple zones can have the same number to group them).
    /// </summary>
    public int ZoneId { get; set; } = 0;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncAchievement</summary>
    public FuncAchievement() { }

    /// <summary>Creates a new FuncAchievement at the specified position</summary>
    public FuncAchievement(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncAchievement at the specified position with team</summary>
    public FuncAchievement(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "zone_id", ZoneId, 0);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
