// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A spawn location associated with a spawn manager.
/// </summary>
public partial class EntitySpawnPoint : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "entity_spawn_point";

    /// <summary>
    /// Name of the spawn manager entity we are associated with.
    /// </summary>
    public string? SpawnManagerName { get; set; }

    /// <summary>Creates a new EntitySpawnPoint</summary>
    public EntitySpawnPoint() { }

    /// <summary>Creates a new EntitySpawnPoint at the specified position</summary>
    public EntitySpawnPoint(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "spawn_manager_name", SpawnManagerName);
    }
}
