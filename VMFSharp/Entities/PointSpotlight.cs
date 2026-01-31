// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity to draw a spotlight. Will draw a beam when the player views it side on, and a halo when it's facing towards the player.  Unless the 'No Dynamic Light' spawnflag is checked, it will also create a dynamic light wherever the end of the spotlight rests.
/// </summary>
public partial class PointSpotlight : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "point_spotlight";

    /// <summary>
    /// If set, this spotlight won't trace for solids.
    /// </summary>
    public StartDisabled IgnoreSolid { get; set; } = StartDisabled.No;

    /// <summary>
    /// Length of the spotlight beam.
    /// </summary>
    public int Spotlightlength { get; set; } = 500;

    /// <summary>
    /// Width of the spotlight beam.
    /// </summary>
    public int Spotlightwidth { get; set; } = 50;

    /// <summary>
    /// Color (R G B)
    /// </summary>
    public SourceColor Rendercolor { get; set; } = new SourceColor(255, 255, 255);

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

    /// <summary>Start On</summary>
    public bool StartOn
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>No Dynamic Light</summary>
    public bool NoDynamicLight
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new PointSpotlight</summary>
    public PointSpotlight() { }

    /// <summary>Creates a new PointSpotlight at the specified position</summary>
    public PointSpotlight(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "IgnoreSolid", IgnoreSolid, StartDisabled.No);
        WriteProperty(sb, indent, "spotlightlength", Spotlightlength, 500);
        WriteProperty(sb, indent, "spotlightwidth", Spotlightwidth, 50);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "HDRColorScale", HDRColorScale, 1.0f);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        WriteProperty(sb, indent, "mindxlevel", Mindxlevel, Mindxlevel.DefaultLowest);
        WriteProperty(sb, indent, "maxdxlevel", Maxdxlevel, Maxdxlevel.DefaultHighest);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
