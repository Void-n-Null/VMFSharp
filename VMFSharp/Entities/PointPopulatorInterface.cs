// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity interface to the populator.
/// </summary>
public partial class PointPopulatorInterface : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "point_populator_interface";

    /// <summary>Creates a new PointPopulatorInterface</summary>
    public PointPopulatorInterface() { }

    /// <summary>Creates a new PointPopulatorInterface at the specified position</summary>
    public PointPopulatorInterface(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
