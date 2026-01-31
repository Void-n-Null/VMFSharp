// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Send enter/exit outputs when ball or player with ball enter/exits
/// </summary>
public partial class TriggerPasstimeBall : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_passtime_ball";

    /// <summary>Creates a new TriggerPasstimeBall</summary>
    public TriggerPasstimeBall() { }

    /// <summary>Creates a new TriggerPasstimeBall at the specified position</summary>
    public TriggerPasstimeBall(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
