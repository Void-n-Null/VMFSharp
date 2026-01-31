// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity interface to the TF nav mesh.
/// </summary>
public partial class TfPointNavInterface : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_point_nav_interface";

    /// <summary>Creates a new TfPointNavInterface</summary>
    public TfPointNavInterface() { }

    /// <summary>Creates a new TfPointNavInterface at the specified position</summary>
    public TfPointNavInterface(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
