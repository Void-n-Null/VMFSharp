// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Robot Destruction spawn group. This groups the Robot Destruction spawn points
/// </summary>
public partial class TfRobotDestructionSpawnGroup : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_robot_destruction_spawn_group";

    /// <summary>
    /// Respawn time for this group
    /// </summary>
    public float RespawnTime { get; set; } = 0f;

    /// <summary>
    /// This group's number.  Affect's UI position and spawn priority
    /// </summary>
    public int GroupNumber { get; set; } = 0;

    /// <summary>
    /// Team Number
    /// </summary>
    public Team_4 TeamNumber { get; set; } = Team_4.Red;

    /// <summary>
    /// HUD icon to use for this group
    /// </summary>
    public string? HudIcon { get; set; } = "../HUD/hud_bot_worker_outline_blue";

    /// <summary>
    /// Scale the owning team's respawn time by this amount when this group is dead.
    /// </summary>
    public float RespawnReductionScale { get; set; } = 0f;

    /// <summary>Creates a new TfRobotDestructionSpawnGroup</summary>
    public TfRobotDestructionSpawnGroup() { }

    /// <summary>Creates a new TfRobotDestructionSpawnGroup at the specified position</summary>
    public TfRobotDestructionSpawnGroup(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "respawn_time", RespawnTime, 0f);
        WriteProperty(sb, indent, "group_number", GroupNumber, 0);
        WriteProperty(sb, indent, "team_number", TeamNumber, Team_4.Red);
        WriteProperty(sb, indent, "hud_icon", HudIcon);
        WriteProperty(sb, indent, "respawn_reduction_scale", RespawnReductionScale, 0f);
    }
}
