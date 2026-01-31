// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Designates a respawn room for a team.
/// </summary>
public partial class FuncRespawnroom : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_respawnroom";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncRespawnroom</summary>
    public FuncRespawnroom() { }

    /// <summary>Creates a new FuncRespawnroom at the specified position</summary>
    public FuncRespawnroom(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncRespawnroom at the specified position with team</summary>
    public FuncRespawnroom(Vector3 origin, Team team) : base(origin)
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
