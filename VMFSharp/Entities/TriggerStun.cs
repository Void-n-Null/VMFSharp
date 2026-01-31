// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger volume that stuns entities that touch it.
/// </summary>
public partial class TriggerStun : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_stun";

    /// <summary>
    /// Delay after an entity touches that we fire our first stun.
    /// </summary>
    public float TriggerDelay { get; set; } = 0f;

    /// <summary>
    /// Length of the stun effect.
    /// </summary>
    public float StunDuration { get; set; } = 0f;

    /// <summary>
    /// 0 to 1 - Amount to reduce the player's move speed. 1 is 100% immobile.
    /// </summary>
    public float MoveSpeedReduction { get; set; } = 0f;

    /// <summary>
    /// Stun Type
    /// </summary>
    public StunType StunType { get; set; } = StunType.Movement;

    /// <summary>
    /// Stun Effects
    /// </summary>
    public CtfOvertime StunEffects { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new TriggerStun</summary>
    public TriggerStun() { }

    /// <summary>Creates a new TriggerStun at the specified position</summary>
    public TriggerStun(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "trigger_delay", TriggerDelay, 0f);
        WriteProperty(sb, indent, "stun_duration", StunDuration, 0f);
        WriteProperty(sb, indent, "move_speed_reduction", MoveSpeedReduction, 0f);
        WriteProperty(sb, indent, "stun_type", StunType, StunType.Movement);
        WriteProperty(sb, indent, "stun_effects", StunEffects, CtfOvertime.No);
    }
}
