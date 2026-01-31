// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Robot Destruction Robot spawn point.
/// </summary>
public partial class TfRobotDestructionRobotSpawn : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_robot_destruction_robot_spawn";

    /// <summary>
    /// The health for the robot
    /// </summary>
    public int Health { get; set; } = 500;

    /// <summary>
    /// The number of point-giving gibs to spawn on death
    /// </summary>
    public int Gibs { get; set; } = 0;

    /// <summary>
    /// Robot Style
    /// </summary>
    public RobotType Type { get; set; } = RobotType.Frustum;

    /// <summary>
    /// Which group this spawn belongs to
    /// </summary>
    public string? Spawngroup { get; set; }

    /// <summary>
    /// Which path_track to head towards first
    /// </summary>
    public string? Startpath { get; set; }

    /// <summary>Creates a new TfRobotDestructionRobotSpawn</summary>
    public TfRobotDestructionRobotSpawn() { }

    /// <summary>Creates a new TfRobotDestructionRobotSpawn at the specified position</summary>
    public TfRobotDestructionRobotSpawn(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "health", Health, 500);
        WriteProperty(sb, indent, "gibs", Gibs, 0);
        WriteProperty(sb, indent, "type", Type, RobotType.Frustum);
        WriteProperty(sb, indent, "spawngroup", Spawngroup);
        WriteProperty(sb, indent, "startpath", Startpath);
    }
}
