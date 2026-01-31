// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Ammo Pack Medium
/// </summary>
public partial class ItemAmmopackMedium : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_ammopack_medium";

    /// <summary>Creates a new ItemAmmopackMedium</summary>
    public ItemAmmopackMedium() { }

    /// <summary>Creates a new ItemAmmopackMedium at the specified position</summary>
    public ItemAmmopackMedium(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
