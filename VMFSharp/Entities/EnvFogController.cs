// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that controls the fog and view distance in the map.
/// </summary>
public partial class EnvFogController : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_fog_controller";

    /// <summary>
    /// Fog Enable
    /// </summary>
    public StartDisabled Fogenable { get; set; } = StartDisabled.No;

    /// <summary>
    /// Fog Blend
    /// </summary>
    public StartDisabled Fogblend { get; set; } = StartDisabled.No;

    /// <summary>
    /// Use Angles for Fog Dir
    /// </summary>
    public StartDisabled UseAngles { get; set; } = StartDisabled.No;

    /// <summary>
    /// Primary Fog Color
    /// </summary>
    public SourceColor Fogcolor { get; set; } = new SourceColor(255, 255, 255);

    /// <summary>
    /// Secondary Fog Color
    /// </summary>
    public SourceColor Fogcolor2 { get; set; } = new SourceColor(255, 255, 255);

    /// <summary>
    /// Primary Fog Direction
    /// </summary>
    public string? Fogdir { get; set; } = "1 0 0";

    /// <summary>
    /// Fog Start
    /// </summary>
    public string? Fogstart { get; set; } = "500.0";

    /// <summary>
    /// Fog End
    /// </summary>
    public string? Fogend { get; set; } = "2000.0";

    /// <summary>
    /// Fog Max Density [0..1]
    /// </summary>
    public float Fogmaxdensity { get; set; } = 1f;

    /// <summary>
    /// Use Radial Fog?
    /// </summary>
    public StartDisabled Fogradial { get; set; } = StartDisabled.No;

    /// <summary>
    /// Interpolate time
    /// </summary>
    public float Foglerptime { get; set; } = 0f;

    /// <summary>
    /// Far Z Clip Plane
    /// </summary>
    public string? Farz { get; set; } = "-1";

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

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

    /// <summary>Master (Has priority if multiple env_fog_controllers exist)</summary>
    public bool MasterHasPriorityIfMultipleEnv_Fog_ControllersExist
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new EnvFogController</summary>
    public EnvFogController() { }

    /// <summary>Creates a new EnvFogController at the specified position</summary>
    public EnvFogController(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "fogenable", Fogenable, StartDisabled.No);
        WriteProperty(sb, indent, "fogblend", Fogblend, StartDisabled.No);
        WriteProperty(sb, indent, "use_angles", UseAngles, StartDisabled.No);
        WriteProperty(sb, indent, "fogcolor", Fogcolor.ToVmfString());
        WriteProperty(sb, indent, "fogcolor2", Fogcolor2.ToVmfString());
        WriteProperty(sb, indent, "fogdir", Fogdir);
        WriteProperty(sb, indent, "fogstart", Fogstart);
        WriteProperty(sb, indent, "fogend", Fogend);
        WriteProperty(sb, indent, "fogmaxdensity", Fogmaxdensity, 1f);
        WriteProperty(sb, indent, "fogradial", Fogradial, StartDisabled.No);
        WriteProperty(sb, indent, "foglerptime", Foglerptime, 0f);
        WriteProperty(sb, indent, "farz", Farz);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "mindxlevel", Mindxlevel, Mindxlevel.DefaultLowest);
        WriteProperty(sb, indent, "maxdxlevel", Maxdxlevel, Maxdxlevel.DefaultHighest);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
