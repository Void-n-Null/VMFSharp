// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Health Kit Medium
/// </summary>
public partial class ItemHealthkitMedium : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_healthkit_medium";

    /// <summary>Creates a new ItemHealthkitMedium</summary>
    public ItemHealthkitMedium() { }

    /// <summary>Creates a new ItemHealthkitMedium at the specified position</summary>
    public ItemHealthkitMedium(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
