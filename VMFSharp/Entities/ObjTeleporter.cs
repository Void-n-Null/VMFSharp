// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF2 Teleporter
/// </summary>
public partial class ObjTeleporter : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "obj_teleporter";

    /// <summary>
    /// Starting Upgrade Level
    /// </summary>
    public UpgradeLevel Defaultupgrade { get; set; } = UpgradeLevel.Level1;

    /// <summary>
    /// Type
    /// </summary>
    public TeleporterType TeleporterType { get; set; } = TeleporterType.Entrance;

    /// <summary>
    /// The teleporter linked to this one.
    /// </summary>
    public string? MatchingTeleporter { get; set; }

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

    /// <summary>Creates a new ObjTeleporter</summary>
    public ObjTeleporter() { }

    /// <summary>Creates a new ObjTeleporter at the specified position</summary>
    public ObjTeleporter(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new ObjTeleporter at the specified position with team</summary>
    public ObjTeleporter(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "defaultupgrade", Defaultupgrade, UpgradeLevel.Level1);
        WriteProperty(sb, indent, "teleporterType", TeleporterType, TeleporterType.Entrance);
        WriteProperty(sb, indent, "matchingTeleporter", MatchingTeleporter);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
