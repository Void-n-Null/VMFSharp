// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Brushes that become visible to enemy players when they get close. Use them to mark areas that they're unable to enter (i.e. respawn rooms).
/// </summary>
public partial class FuncRespawnroomvisualizer : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_respawnroomvisualizer";

    /// <summary>
    /// The func_respawnroom that this entity is visualizing. This entity will have its team matched to that for the func_respawnroom, and will have it updated if the func_respawnroom ever changes team.
    /// </summary>
    public string? Respawnroomname { get; set; }

    /// <summary>
    /// Used to control the solidity/collision of these brushes.
    /// </summary>
    public Solidity Solidity { get; set; } = Solidity.NeverSolid;

    /// <summary>
    /// Set this if this brush casts lightmap shadows.
    /// </summary>
    public CtfOvertime VradBrushCastShadows { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Determines if this area is solid to enemy players.
    /// </summary>
    public CtfOvertime SolidToEnemies { get; set; } = CtfOvertime.Yes;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Ignore player +USE</summary>
    public bool IgnorePlayerUSE
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new FuncRespawnroomvisualizer</summary>
    public FuncRespawnroomvisualizer() { }

    /// <summary>Creates a new FuncRespawnroomvisualizer at the specified position</summary>
    public FuncRespawnroomvisualizer(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "respawnroomname", Respawnroomname);
        WriteProperty(sb, indent, "Solidity", Solidity, Solidity.NeverSolid);
        WriteProperty(sb, indent, "vrad_brush_cast_shadows", VradBrushCastShadows, CtfOvertime.No);
        WriteProperty(sb, indent, "solid_to_enemies", SolidToEnemies, CtfOvertime.Yes);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
