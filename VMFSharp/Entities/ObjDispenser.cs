// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF2 Dispenser
/// </summary>
public partial class ObjDispenser : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "obj_dispenser";

    /// <summary>
    /// Starting Upgrade Level
    /// </summary>
    public UpgradeLevel Defaultupgrade { get; set; } = UpgradeLevel.Level1;

    /// <summary>
    /// Team
    /// </summary>
    public Team_4 TeamNum { get; set; } = Team_4.Red;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Upgradable</summary>
    public bool Upgradable
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Invulnerable</summary>
    public bool Invulnerable
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new ObjDispenser</summary>
    public ObjDispenser() { }

    /// <summary>Creates a new ObjDispenser at the specified position</summary>
    public ObjDispenser(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new ObjDispenser at the specified position with team</summary>
    public ObjDispenser(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "defaultupgrade", Defaultupgrade, UpgradeLevel.Level1);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
