// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity that ends the match and triggers an intermission.
/// </summary>
public partial class PointIntermission : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "point_intermission";

    /// <summary>Creates a new PointIntermission</summary>
    public PointIntermission() { }

    /// <summary>Creates a new PointIntermission at the specified position</summary>
    public PointIntermission(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
