// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that controls the drawing of a sprite in the world.
/// </summary>
public partial class EnvSprite : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_sprite";

    /// <summary>
    /// Rate at which the sprite should animate, if at all.
    /// </summary>
    public string? Framerate { get; set; } = "10.0";

    /// <summary>
    /// Material of the sprite to be drawn.
    /// </summary>
    public string? Model { get; set; } = "sprites/glow01.spr";

    /// <summary>
    /// Scale multiplier of the sprite.
    /// </summary>
    public string? Scale { get; set; }

    /// <summary>
    /// Size of the glow to be rendered for visibility testing. Must be larger than the distance from the sprite center to empty space.  So if this glow is inside geometry (like a light bulb), set this value to be bigger than the bulb's radius. Any time a sphere of this radius would be visible (poking through any nearby geometry), the glow will be rendered.
    /// </summary>
    public float GlowProxySize { get; set; } = 2.0f;

    /// <summary>
    /// float value to multiply sprite color by when running in HDR mode.
    /// </summary>
    public float HDRColorScale { get; set; } = 1.0f;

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

    /// <summary>
    /// Used to set a non-standard rendering mode on this entity. See also 'FX Amount' and 'FX Color'.
    /// </summary>
    public Rendermode Rendermode { get; set; } = Rendermode.Normal;

    /// <summary>
    /// The FX amount is used by the selected Render Mode.
    /// </summary>
    public int Renderamt { get; set; } = 255;

    /// <summary>
    /// The FX color is used by the selected Render Mode.
    /// </summary>
    public SourceColor Rendercolor { get; set; } = new SourceColor(255, 255, 255);

    /// <summary>
    /// Disable Receiving Shadows
    /// </summary>
    public StartDisabled Disablereceiveshadows { get; set; } = StartDisabled.No;

    /// <summary>
    /// Render FX
    /// </summary>
    public Renderfx Renderfx { get; set; } = Renderfx.Normal;

    /// <summary>
    /// Minimum DX Level
    /// </summary>
    public Mindxlevel Mindxlevel { get; set; } = Mindxlevel.DefaultLowest;

    /// <summary>
    /// Maximum DX Level
    /// </summary>
    public Maxdxlevel Maxdxlevel { get; set; } = Maxdxlevel.DefaultHighest;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Start on</summary>
    public bool StartOn
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Play Once</summary>
    public bool PlayOnce
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new EnvSprite</summary>
    public EnvSprite() { }

    /// <summary>Creates a new EnvSprite at the specified position</summary>
    public EnvSprite(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "framerate", Framerate);
        WriteProperty(sb, indent, "model", Model);
        WriteProperty(sb, indent, "scale", Scale);
        WriteProperty(sb, indent, "GlowProxySize", GlowProxySize, 2.0f);
        WriteProperty(sb, indent, "HDRColorScale", HDRColorScale, 1.0f);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        WriteProperty(sb, indent, "mindxlevel", Mindxlevel, Mindxlevel.DefaultLowest);
        WriteProperty(sb, indent, "maxdxlevel", Maxdxlevel, Maxdxlevel.DefaultHighest);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
