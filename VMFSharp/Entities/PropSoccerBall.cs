// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Soccer Ball
/// </summary>
public partial class PropSoccerBall : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "prop_soccer_ball";

    /// <summary>
    /// The name of the trigger(s) to try and touch
    /// </summary>
    public string? TriggerName { get; set; }

    /// <summary>Creates a new PropSoccerBall</summary>
    public PropSoccerBall() { }

    /// <summary>Creates a new PropSoccerBall at the specified position</summary>
    public PropSoccerBall(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "trigger_name", TriggerName);
    }
}
