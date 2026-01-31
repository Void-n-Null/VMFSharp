// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// Holds a numeric value and performs arithmetic operations upon it. If either the minimum or maximum  legal value is nonzero, OutValue will be clamped to the legal range, and the OnHitMin/OnHitMax  outputs will be fired at the appropriate times. If both min and max are set to zero, no clamping is  performed and only the OutValue output will be fired.
/// </summary>
public partial class MathCounter : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "math_counter";

    /// <summary>
    /// Starting value for the counter.
    /// </summary>
    public int Startvalue { get; set; } = 0;

    /// <summary>
    /// Minimum legal value for the counter. If min=0 and max=0, no clamping is performed.
    /// </summary>
    public int Min { get; set; } = 0;

    /// <summary>
    /// Maximum legal value for the counter. If min=0 and max=0, no clamping is performed.
    /// </summary>
    public int Max { get; set; } = 0;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// Start Disabled
    /// </summary>
    public StartDisabled StartDisabled { get; set; } = StartDisabled.No;

    /// <summary>Creates a new MathCounter</summary>
    public MathCounter() { }

    /// <summary>Creates a new MathCounter at the specified position</summary>
    public MathCounter(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "startvalue", Startvalue, 0);
        WriteProperty(sb, indent, "min", Min, 0);
        WriteProperty(sb, indent, "max", Max, 0);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
    }
}
