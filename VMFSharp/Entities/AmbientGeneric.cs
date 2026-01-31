// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// Universal ambient sound. Use it to play and control a single sound.
/// </summary>
public partial class AmbientGeneric : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "ambient_generic";

    /// <summary>
    /// Name of the GameSound entry for the sound to play. Also supports direct .wav filenames.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Sound volume, expressed as a range from 0 to 10, where 10 is the loudest.
    /// </summary>
    public int Health { get; set; } = 10;

    /// <summary>
    /// Dynamic Presets
    /// </summary>
    public Preset Preset { get; set; } = Preset.None;

    /// <summary>
    /// Start Volume
    /// </summary>
    public int Volstart { get; set; } = 0;

    /// <summary>
    /// Fade in time in seconds (0-100)
    /// </summary>
    public int Fadeinsecs { get; set; } = 0;

    /// <summary>
    /// Fade out time in seconds (0-100)
    /// </summary>
    public int Fadeoutsecs { get; set; } = 0;

    /// <summary>
    /// Sound pitch, expressed as a range from 1 to 255, where 100 is the sound's default pitch.
    /// </summary>
    public int Pitch { get; set; } = 100;

    /// <summary>
    /// Start Pitch
    /// </summary>
    public int Pitchstart { get; set; } = 100;

    /// <summary>
    /// Spin up time (0-100)
    /// </summary>
    public int Spinup { get; set; } = 0;

    /// <summary>
    /// Spin down time (0-100)
    /// </summary>
    public int Spindown { get; set; } = 0;

    /// <summary>
    /// LFO type 0)off 1)sqr 2)tri 3)rnd
    /// </summary>
    public int Lfotype { get; set; } = 0;

    /// <summary>
    /// LFO rate (0-1000)
    /// </summary>
    public int Lforate { get; set; } = 0;

    /// <summary>
    /// LFO mod pitch (0-100)
    /// </summary>
    public int Lfomodpitch { get; set; } = 0;

    /// <summary>
    /// LFO mod vol (0-100)
    /// </summary>
    public int Lfomodvol { get; set; } = 0;

    /// <summary>
    /// Incremental Spinup Count
    /// </summary>
    public int Cspinup { get; set; } = 0;

    /// <summary>
    /// Maximum distance at which this sound is audible.
    /// </summary>
    public string? Radius { get; set; } = "1250";

    /// <summary>
    /// If an entity is specified, sound will come from this named entity instead of the location of ambient_generic.
    /// </summary>
    public string? SourceEntityName { get; set; }

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Play everywhere</summary>
    public bool PlayEverywhere
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Start Silent</summary>
    public bool StartSilent
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>Is NOT Looped</summary>
    public bool IsNOTLooped
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Creates a new AmbientGeneric</summary>
    public AmbientGeneric() { }

    /// <summary>Creates a new AmbientGeneric at the specified position</summary>
    public AmbientGeneric(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "message", Message);
        WriteProperty(sb, indent, "health", Health, 10);
        WriteProperty(sb, indent, "preset", Preset, Preset.None);
        WriteProperty(sb, indent, "volstart", Volstart, 0);
        WriteProperty(sb, indent, "fadeinsecs", Fadeinsecs, 0);
        WriteProperty(sb, indent, "fadeoutsecs", Fadeoutsecs, 0);
        WriteProperty(sb, indent, "pitch", Pitch, 100);
        WriteProperty(sb, indent, "pitchstart", Pitchstart, 100);
        WriteProperty(sb, indent, "spinup", Spinup, 0);
        WriteProperty(sb, indent, "spindown", Spindown, 0);
        WriteProperty(sb, indent, "lfotype", Lfotype, 0);
        WriteProperty(sb, indent, "lforate", Lforate, 0);
        WriteProperty(sb, indent, "lfomodpitch", Lfomodpitch, 0);
        WriteProperty(sb, indent, "lfomodvol", Lfomodvol, 0);
        WriteProperty(sb, indent, "cspinup", Cspinup, 0);
        WriteProperty(sb, indent, "radius", Radius);
        WriteProperty(sb, indent, "SourceEntityName", SourceEntityName);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
