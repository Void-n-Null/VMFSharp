// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Just marks a ball spawnpoint. Won't be used if disabled.
/// </summary>
public partial class InfoPasstimeBallSpawn : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "info_passtime_ball_spawn";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new InfoPasstimeBallSpawn</summary>
    public InfoPasstimeBallSpawn() { }

    /// <summary>Creates a new InfoPasstimeBallSpawn at the specified position</summary>
    public InfoPasstimeBallSpawn(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new InfoPasstimeBallSpawn at the specified position with team</summary>
    public InfoPasstimeBallSpawn(Vector3 origin, Team team) : base(origin)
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
