// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Cant use the ball here.
/// </summary>
public partial class FuncPasstimeNoBallZone : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_passtime_no_ball_zone";

    /// <summary>Creates a new FuncPasstimeNoBallZone</summary>
    public FuncPasstimeNoBallZone() { }

    /// <summary>Creates a new FuncPasstimeNoBallZone at the specified position</summary>
    public FuncPasstimeNoBallZone(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
