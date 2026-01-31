// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that shoots like player weapons.
/// </summary>
public partial class TfPointWeaponMimic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_point_weapon_mimic";

    /// <summary>
    /// Which projectiles to fire.
    /// </summary>
    public WeaponType WeaponType { get; set; } = WeaponType.Rockets;

    /// <summary>
    /// The sound to be played when we fired.
    /// </summary>
    public string? FireSound { get; set; }

    /// <summary>
    /// The particle effect to be played when we fired.
    /// </summary>
    public string? ParticleEffect { get; set; }

    /// <summary>
    /// The model to apply onto projectiles we fire.
    /// </summary>
    public string? ModelOverride { get; set; }

    /// <summary>
    /// Scale for the projectile model.
    /// </summary>
    public float ModelScale { get; set; } = 1f;

    /// <summary>
    /// Minimum speed for each projectile.
    /// </summary>
    public float SpeedMin { get; set; } = 1000f;

    /// <summary>
    /// Maximum speed for each projectile.
    /// </summary>
    public float SpeedMax { get; set; } = 1000f;

    /// <summary>
    /// Damage for the projectile.
    /// </summary>
    public float Damage { get; set; } = 75f;

    /// <summary>
    /// Splash radius for the projectile.
    /// </summary>
    public float SplashRadius { get; set; } = 50f;

    /// <summary>
    /// Random spread for each projectile fired.
    /// </summary>
    public float SpreadAngle { get; set; } = 0f;

    /// <summary>
    /// All shots are crits.
    /// </summary>
    public CtfOvertime Crits { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new TfPointWeaponMimic</summary>
    public TfPointWeaponMimic() { }

    /// <summary>Creates a new TfPointWeaponMimic at the specified position</summary>
    public TfPointWeaponMimic(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "WeaponType", WeaponType, WeaponType.Rockets);
        WriteProperty(sb, indent, "FireSound", FireSound);
        WriteProperty(sb, indent, "ParticleEffect", ParticleEffect);
        WriteProperty(sb, indent, "ModelOverride", ModelOverride);
        WriteProperty(sb, indent, "ModelScale", ModelScale, 1f);
        WriteProperty(sb, indent, "SpeedMin", SpeedMin, 1000f);
        WriteProperty(sb, indent, "SpeedMax", SpeedMax, 1000f);
        WriteProperty(sb, indent, "Damage", Damage, 75f);
        WriteProperty(sb, indent, "SplashRadius", SplashRadius, 50f);
        WriteProperty(sb, indent, "SpreadAngle", SpreadAngle, 0f);
        WriteProperty(sb, indent, "Crits", Crits, CtfOvertime.No);
    }
}
