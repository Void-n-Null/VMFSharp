// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Temporary Crit Powerup. Powerup effect wears off. Powerup respawns automatically
/// </summary>
public partial class ItemPowerupCrit : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_powerup_crit";

    /// <summary>Creates a new ItemPowerupCrit</summary>
    public ItemPowerupCrit() { }

    /// <summary>Creates a new ItemPowerupCrit at the specified position</summary>
    public ItemPowerupCrit(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
