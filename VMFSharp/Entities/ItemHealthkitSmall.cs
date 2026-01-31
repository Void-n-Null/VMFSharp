// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Health Kit Small
/// </summary>
public partial class ItemHealthkitSmall : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_healthkit_small";

    /// <summary>Creates a new ItemHealthkitSmall</summary>
    public ItemHealthkitSmall() { }

    /// <summary>Creates a new ItemHealthkitSmall at the specified position</summary>
    public ItemHealthkitSmall(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
