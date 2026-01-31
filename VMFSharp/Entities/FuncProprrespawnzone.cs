// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Zone that handles respawning and distribution of clientside physics props.
/// </summary>
public partial class FuncProprrespawnzone : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_proprrespawnzone";

    /// <summary>Creates a new FuncProprrespawnzone</summary>
    public FuncProprrespawnzone() { }

    /// <summary>Creates a new FuncProprrespawnzone at the specified position</summary>
    public FuncProprrespawnzone(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
