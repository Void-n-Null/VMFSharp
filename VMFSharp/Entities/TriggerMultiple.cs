// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger volume that can be triggered multiple times.
/// </summary>
public partial class TriggerMultiple : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_multiple";

    /// <summary>
    /// Amount of time, in seconds, after the trigger_multiple has triggered before it can be triggered again. If set to -1, it will never trigger again (in which case you should just use a trigger_once).
    /// </summary>
    public int Wait { get; set; } = 1;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// The name of this entity's parent in the movement hierarchy. Entities with parents move with their parent.
    /// </summary>
    public string? Parentname { get; set; }

    /// <summary>
    /// Start Disabled
    /// </summary>
    public StartDisabled StartDisabled { get; set; } = StartDisabled.No;

    /// <summary>
    /// Filter to use to see if activator triggers me. See filter_activator_name for more explanation.
    /// </summary>
    public string? Filtername { get; set; }

    /// <summary>
    /// Name by which this entity is linked to another entity in a different map. When the player transitions to a new map, entities in the new map with globalnames matching entities in the previous map will have the previous map's state copied over their state.
    /// </summary>
    public string? Globalname { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Clients</summary>
    public bool Clients
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>NPCs</summary>
    public bool NPCs
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Pushables</summary>
    public bool Pushables
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Physics Objects</summary>
    public bool PhysicsObjects
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Only player ally NPCs</summary>
    public bool OnlyPlayerAllyNPCs
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>Only clients in vehicles</summary>
    public bool OnlyClientsInVehicles
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Everything (not including physics debris)</summary>
    public bool EverythingNotIncludingPhysicsDebris
    {
        get => (SpawnFlags & 64) != 0;
        set => SpawnFlags = value ? SpawnFlags | 64 : SpawnFlags & ~64;
    }

    /// <summary>Only clients *not* in vehicles</summary>
    public bool OnlyClientsNotInVehicles
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Physics debris</summary>
    public bool PhysicsDebris
    {
        get => (SpawnFlags & 1024) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1024 : SpawnFlags & ~1024;
    }

    /// <summary>Only NPCs in vehicles (respects player ally flag)</summary>
    public bool OnlyNPCsInVehiclesRespectsPlayerAllyFlag
    {
        get => (SpawnFlags & 2048) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2048 : SpawnFlags & ~2048;
    }

    /// <summary>Disallow Bots</summary>
    public bool DisallowBots
    {
        get => (SpawnFlags & 4096) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4096 : SpawnFlags & ~4096;
    }

    /// <summary>Creates a new TriggerMultiple</summary>
    public TriggerMultiple() { }

    /// <summary>Creates a new TriggerMultiple at the specified position</summary>
    public TriggerMultiple(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "wait", Wait, 1);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
        WriteProperty(sb, indent, "filtername", Filtername);
        WriteProperty(sb, indent, "globalname", Globalname);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
