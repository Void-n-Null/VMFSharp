// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger volume that teleports entities that touch it. Entities are teleported to the Remote Destination, and have their angles  set to that of the Remote Destination's. If a Local Destination Landmark is specified, teleported entities are offset from the target  by their initial offset from the landmark, and their angles are left alone.
/// </summary>
public partial class TriggerTeleport : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_teleport";

    /// <summary>
    /// The entity specifying the point to which entities should be teleported.
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// If specified, then teleported entities are offset from the target by their initial offset from the landmark.
    /// </summary>
    public string? Landmark { get; set; }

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

    /// <summary>Preserve angles even when a local landmark is not specified</summary>
    public bool PreserveAnglesEvenWhenALocalLandmarkIsNotSpecified
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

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

    /// <summary>Creates a new TriggerTeleport</summary>
    public TriggerTeleport() { }

    /// <summary>Creates a new TriggerTeleport at the specified position</summary>
    public TriggerTeleport(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target", Target);
        WriteProperty(sb, indent, "landmark", Landmark);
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
