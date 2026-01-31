// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Catapult the player in a given diretion at a given velocity.
/// </summary>
public partial class TriggerCatapult : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_catapult";

    /// <summary>
    /// Speed at which to launch the players (u/sec)
    /// </summary>
    public float PlayerSpeed { get; set; } = 450f;

    /// <summary>
    /// Speed at which to launch physics objects (u/sec)
    /// </summary>
    public float PhysicsSpeed { get; set; } = 450f;

    /// <summary>
    /// Use Threshold Check
    /// </summary>
    public int UseThresholdCheck { get; set; } = 0;

    /// <summary>
    /// Flung object's velocity must be pointing this much at the target. Specify a value between [-1...1] 1 means exactly, 0 means within 180 degrees -1 means any angle is accepted. This is only used if Use Threshold Check is set to yes.
    /// </summary>
    public float EntryAngleTolerance { get; set; } = 0.0f;

    /// <summary>
    /// Try to fling exactly at the speed specified - this prevents the added upward velocity from a launch target.
    /// </summary>
    public int UseExactVelocity { get; set; } = 0;

    /// <summary>
    /// Using exact velocity generates two correct solutions. Use this to force which one you choose.
    /// </summary>
    public ExactVelocityChoiceType ExactVelocityChoiceType { get; set; } = ExactVelocityChoiceType.Best;

    /// <summary>
    /// Flung object must be within this percentage value in order to activate fling. Specify a value between [0...1] (default is .15) This is only used if Use Threshold Check is set to yes.
    /// </summary>
    public float LowerThreshold { get; set; } = 0.15f;

    /// <summary>
    /// Flung object must be within this percentage value in order to activate fling. Specify a value between [0...1] (default is .30) This is only used if Use Threshold Check is set to yes.
    /// </summary>
    public float UpperThreshold { get; set; } = 0.30f;

    /// <summary>
    /// Direction to launch the player in.
    /// </summary>
    public string? LaunchDirection { get; set; } = "0 0 0";

    /// <summary>
    /// Entity to try to 'hit' when we're launched.
    /// </summary>
    public string? LaunchTarget { get; set; }

    /// <summary>
    /// Only check velocity of the touching object - don't actually catapult it.  Use in conjunction with OnCatapulted to create velocity checking triggers.  Only works when Use Threshhold Check is enabled.
    /// </summary>
    public int OnlyVelocityCheck { get; set; } = 0;

    /// <summary>
    /// If a random angular impulse should be applied to physics objects being catapulted.
    /// </summary>
    public int ApplyAngularImpulse { get; set; } = 1;

    /// <summary>
    /// [Launch by target only!]If greater than zero, supress player aircontrol for this number (in seconds). If less than zero use the default (quarter second).
    /// </summary>
    public float AirCtrlSupressionTime { get; set; } = -1.0f;

    /// <summary>Creates a new TriggerCatapult</summary>
    public TriggerCatapult() { }

    /// <summary>Creates a new TriggerCatapult at the specified position</summary>
    public TriggerCatapult(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "playerSpeed", PlayerSpeed, 450f);
        WriteProperty(sb, indent, "physicsSpeed", PhysicsSpeed, 450f);
        WriteProperty(sb, indent, "useThresholdCheck", UseThresholdCheck, 0);
        WriteProperty(sb, indent, "entryAngleTolerance", EntryAngleTolerance, 0.0f);
        WriteProperty(sb, indent, "useExactVelocity", UseExactVelocity, 0);
        WriteProperty(sb, indent, "exactVelocityChoiceType", ExactVelocityChoiceType, ExactVelocityChoiceType.Best);
        WriteProperty(sb, indent, "lowerThreshold", LowerThreshold, 0.15f);
        WriteProperty(sb, indent, "upperThreshold", UpperThreshold, 0.30f);
        WriteProperty(sb, indent, "launchDirection", LaunchDirection);
        WriteProperty(sb, indent, "launchTarget", LaunchTarget);
        WriteProperty(sb, indent, "onlyVelocityCheck", OnlyVelocityCheck, 0);
        WriteProperty(sb, indent, "applyAngularImpulse", ApplyAngularImpulse, 1);
        WriteProperty(sb, indent, "AirCtrlSupressionTime", AirCtrlSupressionTime, -1.0f);
    }
}
