// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that does nothing itself, but can be used to specify the destination for a trigger_teleport entity. An info_target can be used instead.
/// </summary>
public partial class InfoTeleportDestination : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "info_teleport_destination";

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

    /// <summary>Creates a new InfoTeleportDestination</summary>
    public InfoTeleportDestination() { }

    /// <summary>Creates a new InfoTeleportDestination at the specified position</summary>
    public InfoTeleportDestination(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
    }
}
