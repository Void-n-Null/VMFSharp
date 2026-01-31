// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Temporary Uber Powerup. Powerup effect wears off. Powerup respawns automatically
/// </summary>
public partial class ItemPowerupUber : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_powerup_uber";

    /// <summary>Creates a new ItemPowerupUber</summary>
    public ItemPowerupUber() { }

    /// <summary>Creates a new ItemPowerupUber at the specified position</summary>
    public ItemPowerupUber(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
