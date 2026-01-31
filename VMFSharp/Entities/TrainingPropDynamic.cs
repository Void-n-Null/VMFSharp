// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Same a prop_dynamic, but with additional flags for training.
/// </summary>
public partial class TrainingPropDynamic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "training_prop_dynamic";

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Custom collision with grenades and sticky bombs</summary>
    public bool CustomCollisionWithGrenadesAndStickyBombs
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Creates a new TrainingPropDynamic</summary>
    public TrainingPropDynamic() { }

    /// <summary>Creates a new TrainingPropDynamic at the specified position</summary>
    public TrainingPropDynamic(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
