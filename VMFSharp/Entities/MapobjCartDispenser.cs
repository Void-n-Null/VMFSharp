// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF2 Dispenser
/// </summary>
public partial class MapobjCartDispenser : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "mapobj_cart_dispenser";

    /// <summary>
    /// Custom Touch Trigger
    /// </summary>
    public string? TouchTrigger { get; set; }

    /// <summary>
    /// Team
    /// </summary>
    public Team_4 TeamNum { get; set; } = Team_4.Red;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Ignore line of sight check</summary>
    public bool IgnoreLineOfSightCheck
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Don't heal disguised/stealthed spies</summary>
    public bool DonTHealDisguisedStealthedSpies
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Invulnerable</summary>
    public bool Invulnerable
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new MapobjCartDispenser</summary>
    public MapobjCartDispenser() { }

    /// <summary>Creates a new MapobjCartDispenser at the specified position</summary>
    public MapobjCartDispenser(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new MapobjCartDispenser at the specified position with team</summary>
    public MapobjCartDispenser(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "touch_trigger", TouchTrigger);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
