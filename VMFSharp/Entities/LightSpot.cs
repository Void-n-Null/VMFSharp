// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An invisible and directional spotlight.
/// </summary>
public partial class LightSpot : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "light_spot";

    /// <summary>
    /// The name of an entity in the map that the spotlight will point at. This will override the spotlight's angles.
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// Inner (bright) angle
    /// </summary>
    public int InnerCone { get; set; } = 30;

    /// <summary>
    /// Outer (fading) angle
    /// </summary>
    public int Cone { get; set; } = 45;

    /// <summary>
    /// Focus
    /// </summary>
    public int Exponent { get; set; } = 1;

    /// <summary>
    /// This is the distance that light is allowed to cast, in inches.
    /// </summary>
    public int Distance { get; set; } = 0;

    /// <summary>
    /// Pitch
    /// </summary>
    public int Pitch { get; set; } = -90;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// Brightness
    /// </summary>
    public SourceColor Light { get; set; } = new SourceColor(255, 255, 255, 200);

    /// <summary>
    /// BrightnessHDR
    /// </summary>
    public SourceColor LightHDR { get; set; } = new SourceColor(255, 255, 255, 1); // HDR: use base color

    /// <summary>
    /// Amount to scale the light by when compiling for HDR.
    /// </summary>
    public float LightscaleHDR { get; set; } = 1f;

    /// <summary>
    /// Appearance
    /// </summary>
    public Style Style { get; set; } = Style.Normal;

    /// <summary>
    /// Set a custom pattern of light brightness for this light. Pattern format is a string of characters, where 'a' is total darkness, 'z' fully bright. i.e. 'aaggnnttzz' would be a steppy fade in from dark to light.
    /// </summary>
    public string? Pattern { get; set; }

    /// <summary>
    /// Constant
    /// </summary>
    public string? ConstantAttn { get; set; } = "0";

    /// <summary>
    /// Linear
    /// </summary>
    public string? LinearAttn { get; set; } = "0";

    /// <summary>
    /// Quadratic
    /// </summary>
    public string? QuadraticAttn { get; set; } = "1";

    /// <summary>
    /// Distance at which brightness should fall off to 50%. If set, overrides linear constant and quadratic paramaters.
    /// </summary>
    public string? FiftyPercentDistance { get; set; } = "0";

    /// <summary>
    /// Distance at which brightness should fall off to negligible (1/256)%. Must set _fifty_percent_distance to use.
    /// </summary>
    public string? ZeroPercentDistance { get; set; } = "0";

    /// <summary>
    /// If set, causes lights to fall to exactly zero beyond the zero percent distance. May cause unrealistic lightijng if not used carefully.
    /// </summary>
    public int Hardfalloff { get; set; } = 0;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Initially dark</summary>
    public bool InitiallyDark
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new LightSpot</summary>
    public LightSpot() { }

    /// <summary>Creates a new LightSpot at the specified position</summary>
    public LightSpot(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target", Target);
        WriteProperty(sb, indent, "_inner_cone", InnerCone, 30);
        WriteProperty(sb, indent, "_cone", Cone, 45);
        WriteProperty(sb, indent, "_exponent", Exponent, 1);
        WriteProperty(sb, indent, "_distance", Distance, 0);
        WriteProperty(sb, indent, "pitch", Pitch);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "_light", Light.ToVmfString());
        WriteProperty(sb, indent, "_lightHDR", LightHDR.ToVmfString());
        WriteProperty(sb, indent, "_lightscaleHDR", LightscaleHDR, 1f);
        WriteProperty(sb, indent, "style", Style, Style.Normal);
        WriteProperty(sb, indent, "pattern", Pattern);
        WriteProperty(sb, indent, "_constant_attn", ConstantAttn);
        WriteProperty(sb, indent, "_linear_attn", LinearAttn);
        WriteProperty(sb, indent, "_quadratic_attn", QuadraticAttn);
        WriteProperty(sb, indent, "_fifty_percent_distance", FiftyPercentDistance);
        WriteProperty(sb, indent, "_zero_percent_distance", ZeroPercentDistance);
        WriteProperty(sb, indent, "_hardfalloff", Hardfalloff, 0);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
