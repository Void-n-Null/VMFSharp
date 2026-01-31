// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A template to spawn a Stun Drone
/// </summary>
public partial class TfTemplateStunDrone : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_template_stun_drone";

    /// <summary>Creates a new TfTemplateStunDrone</summary>
    public TfTemplateStunDrone() { }

    /// <summary>Creates a new TfTemplateStunDrone at the specified position</summary>
    public TfTemplateStunDrone(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
