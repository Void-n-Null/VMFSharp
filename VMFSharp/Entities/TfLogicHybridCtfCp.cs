// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Hybrid Map Entity. This is used to detect a map that blends the CTF and CP game modes.
/// </summary>
public partial class TfLogicHybridCtfCp : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_hybrid_ctf_cp";

    /// <summary>Creates a new TfLogicHybridCtfCp</summary>
    public TfLogicHybridCtfCp() { }

    /// <summary>Creates a new TfLogicHybridCtfCp at the specified position</summary>
    public TfLogicHybridCtfCp(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
