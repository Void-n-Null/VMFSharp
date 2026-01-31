// Manually created - base Source entity not in TF2 FGD
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A prop_dynamic is a prop that can animate and be toggled on/off at runtime.
/// Use for props that need to move, animate, or change state.
/// For non-moving decorative props, use prop_static instead (better performance).
/// </summary>
public class PropDynamic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "prop_dynamic";

    /// <summary>
    /// Path to the model file (e.g., "models/props_gameplay/resupply_locker.mdl")
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Skin index to use on the model (0 = default)
    /// </summary>
    public int Skin { get; set; } = 0;

    /// <summary>
    /// Collision type for the prop
    /// </summary>
    public PropCollision Solid { get; set; } = PropCollision.VPhysics;

    /// <summary>
    /// Disable shadows cast by this prop
    /// </summary>
    public bool DisableShadows { get; set; } = false;

    /// <summary>
    /// Scale of the model (1.0 = normal, 2.0 = double size)
    /// </summary>
    public float ModelScale { get; set; } = 1.0f;

    /// <summary>
    /// Name of the default animation to play
    /// </summary>
    public string? DefaultAnim { get; set; }

    /// <summary>
    /// Should the animation loop by default?
    /// </summary>
    public bool RandomAnimator { get; set; } = false;

    /// <summary>
    /// Distance at which to fade out the prop (0 = don't fade)
    /// </summary>
    public float FadeDist { get; set; } = 0;

    /// <summary>
    /// Distance at which to start fading out the prop
    /// </summary>
    public float FadeMinDist { get; set; } = 0;

    /// <summary>
    /// Start disabled (invisible and non-solid)
    /// </summary>
    public bool StartDisabled { get; set; } = false;

    /// <summary>
    /// Glow color when glowing (R G B format, e.g., "255 0 0" for red)
    /// </summary>
    public string? GlowColor { get; set; }

    /// <summary>
    /// Distance at which glow becomes visible
    /// </summary>
    public float GlowDist { get; set; } = 0;

    /// <summary>
    /// Enable glow effect on this prop
    /// </summary>
    public bool GlowEnabled { get; set; } = false;
    
    /// <summary>
    /// Parent entity to attach to. The prop will move with its parent.
    /// </summary>
    public string? Parentname { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Start with collision disabled</summary>
    public bool StartWithCollisionDisabled
    {
        get => (SpawnFlags & 256) != 0;
        set => SpawnFlags = value ? SpawnFlags | 256 : SpawnFlags & ~256;
    }

    /// <summary>Creates a new PropDynamic</summary>
    public PropDynamic() { }

    /// <summary>Creates a new PropDynamic at the specified position</summary>
    public PropDynamic(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new PropDynamic with model at the specified position</summary>
    public PropDynamic(Vector3 origin, string model) : base(origin)
    {
        Model = model;
    }

    /// <summary>Creates a new PropDynamic with model, position, and rotation</summary>
    public PropDynamic(Vector3 origin, Vector3 angles, string model) : base(origin)
    {
        Model = model;
        Angles = angles;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "model", Model);
        WriteProperty(sb, indent, "skin", Skin, 0);
        WriteProperty(sb, indent, "solid", (int)Solid, (int)PropCollision.VPhysics);
        WriteProperty(sb, indent, "disableshadows", DisableShadows, false);
        WriteProperty(sb, indent, "modelscale", ModelScale, 1.0f);
        WriteProperty(sb, indent, "DefaultAnim", DefaultAnim);
        WriteProperty(sb, indent, "RandomAnimator", RandomAnimator, false);
        WriteProperty(sb, indent, "fadedist", FadeDist, 0f);
        WriteProperty(sb, indent, "fademindist", FadeMinDist, 0f);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, false);
        WriteProperty(sb, indent, "glowcolor", GlowColor);
        WriteProperty(sb, indent, "glowdist", GlowDist, 0f);
        WriteProperty(sb, indent, "glowenabled", GlowEnabled, false);
        WriteProperty(sb, indent, "parentname", Parentname);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
