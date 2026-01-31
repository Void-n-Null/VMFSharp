// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Designates an area that triggers the flag to reset when it touches the area.
/// </summary>
public partial class FuncRespawnflag : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_respawnflag";

    /// <summary>Creates a new FuncRespawnflag</summary>
    public FuncRespawnflag() { }

    /// <summary>Creates a new FuncRespawnflag at the specified position</summary>
    public FuncRespawnflag(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
