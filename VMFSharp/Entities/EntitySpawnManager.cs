// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that spawns stuff at spawn points.
/// </summary>
public partial class EntitySpawnManager : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "entity_spawn_manager";

    /// <summary>
    /// Name of the entity class we are supposed to spawn.
    /// </summary>
    public string? EntityName { get; set; }

    /// <summary>
    /// Max number of entities to have spawned at one time, if points are available.
    /// </summary>
    public int EntityCount { get; set; } = 0;

    /// <summary>
    /// Time to wait before we spawn a new entity when one is destroyed.
    /// </summary>
    public int RespawnTime { get; set; } = 0;

    /// <summary>
    /// Drop to Ground
    /// </summary>
    public CtfOvertime DropToGround { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Random Rotation
    /// </summary>
    public CtfOvertime RandomRotation { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new EntitySpawnManager</summary>
    public EntitySpawnManager() { }

    /// <summary>Creates a new EntitySpawnManager at the specified position</summary>
    public EntitySpawnManager(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "entity_name", EntityName);
        WriteProperty(sb, indent, "entity_count", EntityCount, 0);
        WriteProperty(sb, indent, "respawn_time", RespawnTime, 0);
        WriteProperty(sb, indent, "drop_to_ground", DropToGround, CtfOvertime.No);
        WriteProperty(sb, indent, "random_rotation", RandomRotation, CtfOvertime.No);
    }
}
