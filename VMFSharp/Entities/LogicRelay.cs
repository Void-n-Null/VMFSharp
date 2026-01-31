// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A message forwarder. Fires an OnTrigger output when triggered, and  can be disabled to prevent forwarding outputs.\n\n Useful as an intermediary between one entity and another for turning  on or off an I/O connection, or as a container for holding a set of  outputs that can be triggered from multiple places.
/// </summary>
public partial class LogicRelay : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "logic_relay";

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// Start Disabled
    /// </summary>
    public StartDisabled StartDisabled { get; set; } = StartDisabled.No;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Only trigger once</summary>
    public bool OnlyTriggerOnce
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Allow fast retrigger</summary>
    public bool AllowFastRetrigger
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new LogicRelay</summary>
    public LogicRelay() { }

    /// <summary>Creates a new LogicRelay at the specified position</summary>
    public LogicRelay(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
