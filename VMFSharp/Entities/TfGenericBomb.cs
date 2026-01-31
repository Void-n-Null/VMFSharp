// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Generic Bomb
/// </summary>
public partial class TfGenericBomb : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_generic_bomb";

    /// <summary>
    /// Amount of damage to do when exploding.
    /// </summary>
    public float Damage { get; set; } = 50f;

    /// <summary>
    /// Explosion radius.
    /// </summary>
    public float Radius { get; set; } = 100f;

    /// <summary>
    /// Health of the bomb.
    /// </summary>
    public int Health { get; set; } = 1;

    /// <summary>
    /// Name of the particle effect to play when exploding.
    /// </summary>
    public string? ExplodeParticle { get; set; }

    /// <summary>
    /// Name of the sound effect to play when exploding.
    /// </summary>
    public string? Sound { get; set; }

    /// <summary>
    /// Friendly Fire
    /// </summary>
    public Friendlyfire Friendlyfire { get; set; } = Friendlyfire.DamageAttackerAndEnemies;

    /// <summary>
    /// Pass the activator in the OnDetonate output
    /// </summary>
    public CtfOvertime PassActivator { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new TfGenericBomb</summary>
    public TfGenericBomb() { }

    /// <summary>Creates a new TfGenericBomb at the specified position</summary>
    public TfGenericBomb(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "damage", Damage, 50f);
        WriteProperty(sb, indent, "radius", Radius, 100f);
        WriteProperty(sb, indent, "health", Health, 1);
        WriteProperty(sb, indent, "explode_particle", ExplodeParticle);
        WriteProperty(sb, indent, "sound", Sound);
        WriteProperty(sb, indent, "friendlyfire", Friendlyfire, Friendlyfire.DamageAttackerAndEnemies);
        WriteProperty(sb, indent, "passActivator", PassActivator, CtfOvertime.No);
    }
}
