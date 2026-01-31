// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters by the class of the activator.  The class number to filter by.  If the filter mode is Allow, only entities whose class matches the given class will  pass the filter. If the filter mode is Disallow, all entities EXCEPT those whose class  matches the given class will pass the filter.
/// </summary>
public partial class FilterTfClass : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_tf_class";

    /// <summary>
    /// Class
    /// </summary>
    public TFClass Tfclass { get; set; } = TFClass.Scout;

    /// <summary>Creates a new FilterTfClass</summary>
    public FilterTfClass() { }

    /// <summary>Creates a new FilterTfClass at the specified position</summary>
    public FilterTfClass(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "tfclass", Tfclass, TFClass.Scout);
    }
}
