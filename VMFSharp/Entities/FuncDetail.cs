// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that turns its brushes into detail brushes. Detail brushes do NOT contribute to visibility in the PVS. World geometry  is not clipped to detail brushes, so if you have a small detail clump attached to a wall, the wall won't be cut up by the detail brush. func_detail is great for high-frequency brush geometry that's visual detail only. It is also ideal for reducing map VIS time.
/// </summary>
public partial class FuncDetail : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_detail";

    /// <summary>
    /// Minimum DX Level
    /// </summary>
    public Mindxlevel Mindxlevel { get; set; } = Mindxlevel.DefaultLowest;

    /// <summary>
    /// Maximum DX Level
    /// </summary>
    public Maxdxlevel Maxdxlevel { get; set; } = Maxdxlevel.DefaultHighest;

    /// <summary>Creates a new FuncDetail</summary>
    public FuncDetail() { }

    /// <summary>Creates a new FuncDetail at the specified position</summary>
    public FuncDetail(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "mindxlevel", Mindxlevel, Mindxlevel.DefaultLowest);
        WriteProperty(sb, indent, "maxdxlevel", Maxdxlevel, Maxdxlevel.DefaultHighest);
    }
}
