// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Ignite the player and burn the player over time.
/// </summary>
public partial class TriggerIgnite : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_ignite";

    /// <summary>
    /// Duration of the after burn effect on the player after leaving the trigger.
    /// </summary>
    public float BurnDuration { get; set; } = 5f;

    /// <summary>
    /// Damage per second while inside the trigger.
    /// </summary>
    public float DamagePercentPerSecond { get; set; } = 10f;

    /// <summary>
    /// Name of the particle that plays when player first touch the trigger.
    /// </summary>
    public string? IgniteParticleName { get; set; }

    /// <summary>
    /// Name of the sound script that plays when player first touch the trigger.
    /// </summary>
    public string? IgniteSoundName { get; set; }

    /// <summary>Creates a new TriggerIgnite</summary>
    public TriggerIgnite() { }

    /// <summary>Creates a new TriggerIgnite at the specified position</summary>
    public TriggerIgnite(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "burn_duration", BurnDuration, 5f);
        WriteProperty(sb, indent, "damage_percent_per_second", DamagePercentPerSecond, 10f);
        WriteProperty(sb, indent, "ignite_particle_name", IgniteParticleName);
        WriteProperty(sb, indent, "ignite_sound_name", IgniteSoundName);
    }
}
