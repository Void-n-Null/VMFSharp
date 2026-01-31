// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Health Kit Full
/// </summary>
public partial class ItemHealthkitFull : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_healthkit_full";

    /// <summary>Creates a new ItemHealthkitFull</summary>
    public ItemHealthkitFull() { }

    /// <summary>Creates a new ItemHealthkitFull at the specified position</summary>
    public ItemHealthkitFull(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
