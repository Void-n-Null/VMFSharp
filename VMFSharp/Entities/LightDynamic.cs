// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An invisible lightsource that changes in some way over time.
/// </summary>
public partial class LightDynamic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "light_dynamic";

    /// <summary>
    /// The name of an entity in the map that the dynamic light will point at.
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// Light color
    /// </summary>
    public SourceColor Light { get; set; } = new SourceColor(255, 255, 255, 200);

    /// <summary>
    /// Light brightness
    /// </summary>
    public int Brightness { get; set; } = 0;

    /// <summary>
    /// Inner (bright) angle
    /// </summary>
    public int InnerCone { get; set; } = 30;

    /// <summary>
    /// Outer (fading) angle
    /// </summary>
    public int Cone { get; set; } = 45;

    /// <summary>
    /// Pitch
    /// </summary>
    public int Pitch { get; set; } = -90;

    /// <summary>
    /// This is the distance that light is allowed to cast, in inches.
    /// </summary>
    public float Distance { get; set; } = 120f;

    /// <summary>
    /// This is the radius of the light, in inches, at the object that it is hitting.
    /// </summary>
    public float SpotlightRadius { get; set; } = 80f;

    /// <summary>
    /// Appearance
    /// </summary>
    public Style Style { get; set; } = Style.Normal;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// The name of this entity's parent in the movement hierarchy. Entities with parents move with their parent.
    /// </summary>
    public string? Parentname { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Do not light world (better perf)</summary>
    public bool DoNotLightWorldBetterPerf
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Do not light models</summary>
    public bool DoNotLightModels
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Add Displacement Alpha</summary>
    public bool AddDisplacementAlpha
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Subtract Displacement Alpha</summary>
    public bool SubtractDisplacementAlpha
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Creates a new LightDynamic</summary>
    public LightDynamic() { }

    /// <summary>Creates a new LightDynamic at the specified position</summary>
    public LightDynamic(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target", Target);
        WriteProperty(sb, indent, "_light", Light.ToVmfString());
        WriteProperty(sb, indent, "brightness", Brightness, 0);
        WriteProperty(sb, indent, "_inner_cone", InnerCone, 30);
        WriteProperty(sb, indent, "_cone", Cone, 45);
        WriteProperty(sb, indent, "pitch", Pitch, -90);
        WriteProperty(sb, indent, "distance", Distance, 120f);
        WriteProperty(sb, indent, "spotlight_radius", SpotlightRadius, 80f);
        WriteProperty(sb, indent, "style", Style, Style.Normal);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
