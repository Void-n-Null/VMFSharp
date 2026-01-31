// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity to control sound in an area. The active soundscape at any time is the last one that had line-of-sight to the player, and was within the radius.
/// </summary>
public partial class EnvSoundscape : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_soundscape";

    /// <summary>
    /// If set to -1, then the player can hear the soundscape as long as he can see it (regardless of distance to it).
    /// </summary>
    public int Radius { get; set; } = 128;

    /// <summary>
    /// The name of the soundscape to use. Corresponds to an entry in the soundscapes*.txt file in the hl2\scripts directory.
    /// </summary>
    public Soundscape Soundscape { get; set; } = Soundscape.Nothing;

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position0 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position1 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position2 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position3 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position4 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position5 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position6 { get; set; }

    /// <summary>
    /// A sound position that will be referenced inside the soundscape text file. Usually used to position a set of sounds within the world.
    /// </summary>
    public string? Position7 { get; set; }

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
    /// Start Disabled
    /// </summary>
    public StartDisabled StartDisabled { get; set; } = StartDisabled.No;

    /// <summary>Creates a new EnvSoundscape</summary>
    public EnvSoundscape() { }

    /// <summary>Creates a new EnvSoundscape at the specified position</summary>
    public EnvSoundscape(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "radius", Radius, 128);
        WriteProperty(sb, indent, "soundscape", Soundscape, Soundscape.Nothing);
        WriteProperty(sb, indent, "position0", Position0);
        WriteProperty(sb, indent, "position1", Position1);
        WriteProperty(sb, indent, "position2", Position2);
        WriteProperty(sb, indent, "position3", Position3);
        WriteProperty(sb, indent, "position4", Position4);
        WriteProperty(sb, indent, "position5", Position5);
        WriteProperty(sb, indent, "position6", Position6);
        WriteProperty(sb, indent, "position7", Position7);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
    }
}
