// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A brush entity that's designed to be used for a player-useable button. When used by the player, it moves to a pressed position.
/// </summary>
public partial class FuncButton : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_button";

    /// <summary>
    /// Specifies the direction of motion to move when the button is used.
    /// </summary>
    public string? Movedir { get; set; } = "0 0 0";

    /// <summary>
    /// The speed that the button moves, in inches per second.
    /// </summary>
    public int Speed { get; set; } = 5;

    /// <summary>
    /// Legacy method of specifying whether or not the button can be shot to activate it. Use the 'Damage Activates' spawnflag instead.
    /// </summary>
    public int Health { get; set; } = 0;

    /// <summary>
    /// The amount, in inches, of the button to leave sticking out of the wall it recedes into when pressed. Negative values make the button recede even further into the wall.
    /// </summary>
    public int Lip { get; set; } = 0;

    /// <summary>
    /// Legacy support: The name of a master entity. If the master hasn't been activated, this button cannot be pressed.
    /// </summary>
    public string? Master { get; set; }

    /// <summary>
    /// Sounds
    /// </summary>
    public Sounds Sounds { get; set; } = Sounds.NoneSilent;

    /// <summary>
    /// Amount of time, in seconds, after the button has been pressed before it returns to the starting position. Once it has returned, it can be used again. If the value is set to -1, the button never returns.
    /// </summary>
    public int Wait { get; set; } = 3;

    /// <summary>
    /// Sound played when the player tries to use the button, and fails because it's locked.
    /// </summary>
    public LockedSound LockedSound { get; set; } = LockedSound.None;

    /// <summary>
    /// Sound played when the button is unlocked.
    /// </summary>
    public UnlockedSound UnlockedSound { get; set; } = UnlockedSound.None;

    /// <summary>
    /// A sentence played when the player tries to use the button, and fails because it's locked.
    /// </summary>
    public LockedSentence LockedSentence { get; set; } = LockedSentence.None;

    /// <summary>
    /// A sentence played when the button is unlocked.
    /// </summary>
    public UnlockedSentence UnlockedSentence { get; set; } = UnlockedSentence.None;

    /// <summary>
    /// The minimum level of ambient light that hits this brush.
    /// </summary>
    public string? Minlight { get; set; }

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
    /// Name of the filter entity that controls which entities can damage us.
    /// </summary>
    public string? Damagefilter { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Don't move</summary>
    public bool DonTMove
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Toggle</summary>
    public bool Toggle
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Touch Activates</summary>
    public bool TouchActivates
    {
        get => (SpawnFlags & 256) != 0;
        set => SpawnFlags = value ? SpawnFlags | 256 : SpawnFlags & ~256;
    }

    /// <summary>Damage Activates</summary>
    public bool DamageActivates
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Use Activates</summary>
    public bool UseActivates
    {
        get => (SpawnFlags & 1024) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1024 : SpawnFlags & ~1024;
    }

    /// <summary>Starts locked</summary>
    public bool StartsLocked
    {
        get => (SpawnFlags & 2048) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2048 : SpawnFlags & ~2048;
    }

    /// <summary>Sparks</summary>
    public bool Sparks
    {
        get => (SpawnFlags & 4096) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4096 : SpawnFlags & ~4096;
    }

    /// <summary>Creates a new FuncButton</summary>
    public FuncButton() { }

    /// <summary>Creates a new FuncButton at the specified position</summary>
    public FuncButton(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "movedir", Movedir);
        WriteProperty(sb, indent, "speed", Speed, 5);
        WriteProperty(sb, indent, "health", Health, 0);
        WriteProperty(sb, indent, "lip", Lip, 0);
        WriteProperty(sb, indent, "master", Master);
        WriteProperty(sb, indent, "sounds", Sounds, Sounds.NoneSilent);
        WriteProperty(sb, indent, "wait", Wait, 3);
        WriteProperty(sb, indent, "locked_sound", LockedSound, LockedSound.None);
        WriteProperty(sb, indent, "unlocked_sound", UnlockedSound, UnlockedSound.None);
        WriteProperty(sb, indent, "locked_sentence", LockedSentence, LockedSentence.None);
        WriteProperty(sb, indent, "unlocked_sentence", UnlockedSentence, UnlockedSentence.None);
        WriteProperty(sb, indent, "_minlight", Minlight);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        WriteProperty(sb, indent, "damagefilter", Damagefilter);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
