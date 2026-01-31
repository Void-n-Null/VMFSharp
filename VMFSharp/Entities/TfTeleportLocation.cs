// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Players teleport locations which will be delete on round start
/// </summary>
public partial class TfTeleportLocation : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_teleport_location";

    /// <summary>Creates a new TfTeleportLocation</summary>
    public TfTeleportLocation() { }

    /// <summary>Creates a new TfTeleportLocation at the specified position</summary>
    public TfTeleportLocation(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
