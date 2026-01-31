// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that fires a timer event at regular, or random, intervals. It can also be set to oscillate between a high and low end, in which case it will fire alternating high/low outputs each time it fires.
/// </summary>
public partial class LogicTimer : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "logic_timer";

    /// <summary>
    /// Use Random Time
    /// </summary>
    public StartDisabled UseRandomTime { get; set; } = StartDisabled.No;

    /// <summary>
    /// If 'Use Random Time' is set, this is the minimum time between timer fires. The time will be a random number between this and the 'Maximum Random Interval'.
    /// </summary>
    public string? LowerRandomBound { get; set; }

    /// <summary>
    /// If 'Use Random Time' is set, this is the maximum time between timer fires. The time will be a random number between the 'Minimum Random Interval' and this.
    /// </summary>
    public string? UpperRandomBound { get; set; }

    /// <summary>
    /// If 'Use Random Time' isn't set, this is the time between timer fires, in seconds.
    /// </summary>
    public string? RefireTime { get; set; }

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

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Oscillator (alternates between OnTimerHigh and OnTimerLow outputs)</summary>
    public bool OscillatorAlternatesBetweenOnTimerHighAndOnTimerLowOutputs
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new LogicTimer</summary>
    public LogicTimer() { }

    /// <summary>Creates a new LogicTimer at the specified position</summary>
    public LogicTimer(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "UseRandomTime", UseRandomTime, StartDisabled.No);
        WriteProperty(sb, indent, "LowerRandomBound", LowerRandomBound);
        WriteProperty(sb, indent, "UpperRandomBound", UpperRandomBound);
        WriteProperty(sb, indent, "RefireTime", RefireTime);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
