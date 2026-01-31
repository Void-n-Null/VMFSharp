// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween Vortex
/// </summary>
public partial class HightowerTeleportVortex : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "hightower_teleport_vortex";

    /// <summary>
    /// The base name of the destination.  (ie. If using 'hell_winner' and 'hell_loser', then 'hell' is the base name.)
    /// </summary>
    public string? TargetBaseName { get; set; }

    /// <summary>
    /// How long the portal should stay open
    /// </summary>
    public float Lifetime { get; set; } = 0f;

    /// <summary>Creates a new HightowerTeleportVortex</summary>
    public HightowerTeleportVortex() { }

    /// <summary>Creates a new HightowerTeleportVortex at the specified position</summary>
    public HightowerTeleportVortex(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target_base_name", TargetBaseName);
        WriteProperty(sb, indent, "lifetime", Lifetime, 0f);
    }
}
