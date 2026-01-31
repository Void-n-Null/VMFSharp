// Manually created - base Source entity not in TF2 FGD
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// logic_auto fires outputs when a map spawns or on new rounds.
/// This entity is used to trigger events at specific game states.
/// </summary>
public class LogicAuto : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "logic_auto";

    /// <summary>
    /// If set, this entity will only fire once per level.
    /// After firing, it will remove itself.
    /// </summary>
    public bool OnlyOnce { get; set; } = true;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>
    /// Remove on fire (spawnflag 1)
    /// If set, the entity removes itself after firing.
    /// </summary>
    public bool RemoveOnFire
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new LogicAuto</summary>
    public LogicAuto()
    {
        // Default: remove after firing once
        RemoveOnFire = true;
    }

    /// <summary>Creates a new LogicAuto at the specified position</summary>
    public LogicAuto(Vector3 origin) : base(origin)
    {
        RemoveOnFire = true;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
