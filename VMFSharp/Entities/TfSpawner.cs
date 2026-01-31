// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that spawns templatized entities.
/// </summary>
public partial class TfSpawner : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_spawner";

    /// <summary>
    /// Total number of entities to spawn over the lifetime of this spawner.
    /// </summary>
    public int Count { get; set; } = 1;

    /// <summary>
    /// Maximum number of simultaneous active entities created by this spawner.
    /// </summary>
    public int MaxActive { get; set; } = 1;

    /// <summary>
    /// Time (in seconds) between spawns
    /// </summary>
    public float Interval { get; set; } = 0f;

    /// <summary>
    /// Template to spawn entities from
    /// </summary>
    public string? Template { get; set; }

    /// <summary>Creates a new TfSpawner</summary>
    public TfSpawner() { }

    /// <summary>Creates a new TfSpawner at the specified position</summary>
    public TfSpawner(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "count", Count, 1);
        WriteProperty(sb, indent, "maxActive", MaxActive, 1);
        WriteProperty(sb, indent, "interval", Interval, 0f);
        WriteProperty(sb, indent, "template", Template);
    }
}
