// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Where players go to buy upgrades for weapons and items.
/// </summary>
public partial class FuncUpgradestation : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_upgradestation";

    /// <summary>Creates a new FuncUpgradestation</summary>
    public FuncUpgradestation() { }

    /// <summary>Creates a new FuncUpgradestation at the specified position</summary>
    public FuncUpgradestation(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
