// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A brush entity for use as a rotating player-useable door.
/// </summary>
public partial class FuncDoorRotating : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_door_rotating";

    /// <summary>
    /// The amount, in degrees, that the button should rotate when it's pressed.
    /// </summary>
    public int Distance { get; set; } = 90;

    /// <summary>
    /// Solid Type
    /// </summary>
    public Solidbsp Solidbsp { get; set; } = Solidbsp.VPhysics;

    /// <summary>
    /// The speed at which the door moves.
    /// </summary>
    public int Speed { get; set; } = 100;

    /// <summary>
    /// Legacy support: The name of a master entity. If the master hasn't been activated, this button cannot be used.
    /// </summary>
    public string? Master { get; set; }

    /// <summary>
    /// Sound to play when the door starts moving.
    /// </summary>
    public string? Noise1 { get; set; }

    /// <summary>
    /// Sound to play when the door stops moving.
    /// </summary>
    public string? Noise2 { get; set; }

    /// <summary>
    /// (Optional) Sound to play when the door starts closing.
    /// </summary>
    public string? Startclosesound { get; set; }

    /// <summary>
    /// (Optional) Sound to play when the door stops closing.
    /// </summary>
    public string? Closesound { get; set; }

    /// <summary>
    /// Amount of time, in seconds, after the door has opened before it closes. Once it has closed, it can be used again. If the value is set to -1, the door never closes itself.
    /// </summary>
    public int Wait { get; set; } = 4;

    /// <summary>
    /// The amount, in inches, of the button to leave sticking out of the wall it recedes into when pressed. Negative values make the button recede even further into the wall.
    /// </summary>
    public int Lip { get; set; } = 0;

    /// <summary>
    /// Amount of damage done to entities that block the movement of this door, per frame.
    /// </summary>
    public int Dmg { get; set; } = 0;

    /// <summary>
    /// If set, this door will close no matter what. Useful for doors that have to close even if the player tries to block them with objects.
    /// </summary>
    public StartDisabled Forceclosed { get; set; } = StartDisabled.No;

    /// <summary>
    /// If set this will change the door's collision group to one that ignore collisions with debris objects (note that this is not compatible with the non-solid-to-player spawnflag).
    /// </summary>
    public StartDisabled Ignoredebris { get; set; } = StartDisabled.No;

    /// <summary>
    /// Message If Triggered
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Health (shoot open)
    /// </summary>
    public int Health { get; set; } = 0;

    /// <summary>
    /// Sound played when the player tries to use the door, and fails because it's locked.
    /// </summary>
    public string? LockedSound { get; set; }

    /// <summary>
    /// Sound played when the button is door.
    /// </summary>
    public string? UnlockedSound { get; set; }

    /// <summary>
    /// Spawn Position
    /// </summary>
    public Spawnpos Spawnpos { get; set; } = Spawnpos.Closed;

    /// <summary>
    /// A sentence played when the player tries to use the door, and fails because it's locked.
    /// </summary>
    public LockedSentence LockedSentence { get; set; } = LockedSentence.None;

    /// <summary>
    /// A sentence played when the door is unlocked.
    /// </summary>
    public UnlockedSentence UnlockedSentence { get; set; } = UnlockedSentence.None;

    /// <summary>
    /// The minimum level of ambient light that hits this brush.
    /// </summary>
    public string? Minlight { get; set; }

    /// <summary>
    /// If set to true, the door's 'Start Sound' will be continually looped until the door finishes moving.
    /// </summary>
    public StartDisabled Loopmovesound { get; set; } = StartDisabled.No;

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
    /// Name by which this entity is linked to another entity in a different map. When the player transitions to a new map, entities in the new map with globalnames matching entities in the previous map will have the previous map's state copied over their state.
    /// </summary>
    public string? Globalname { get; set; }

    /// <summary>
    /// Disable shadows
    /// </summary>
    public StartDisabled Disableshadows { get; set; } = StartDisabled.No;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Reverse Dir</summary>
    public bool ReverseDir
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>One-way</summary>
    public bool OneWay
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>X Axis</summary>
    public bool XAxis
    {
        get => (SpawnFlags & 64) != 0;
        set => SpawnFlags = value ? SpawnFlags | 64 : SpawnFlags & ~64;
    }

    /// <summary>Y Axis</summary>
    public bool YAxis
    {
        get => (SpawnFlags & 128) != 0;
        set => SpawnFlags = value ? SpawnFlags | 128 : SpawnFlags & ~128;
    }

    /// <summary>New func_door +USE rules (NOT for prop_doors!!)</summary>
    public bool NewFunc_DoorUSERulesNOTForProp_Doors
    {
        get => (SpawnFlags & 65536) != 0;
        set => SpawnFlags = value ? SpawnFlags | 65536 : SpawnFlags & ~65536;
    }

    /// <summary>Starts Open - OBSOLETE, use 'Spawn Position' key instead</summary>
    public bool StartsOpenOBSOLETEUseSpawnPositionKeyInstead
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Non-solid to Player</summary>
    public bool NonSolidToPlayer
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Passable</summary>
    public bool Passable
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Toggle</summary>
    public bool Toggle
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Use Opens</summary>
    public bool UseOpens
    {
        get => (SpawnFlags & 256) != 0;
        set => SpawnFlags = value ? SpawnFlags | 256 : SpawnFlags & ~256;
    }

    /// <summary>NPCs Can't</summary>
    public bool NPCsCanT
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Touch Opens</summary>
    public bool TouchOpens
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

    /// <summary>Door Silent</summary>
    public bool DoorSilent
    {
        get => (SpawnFlags & 4096) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4096 : SpawnFlags & ~4096;
    }

    /// <summary>Creates a new FuncDoorRotating</summary>
    public FuncDoorRotating() { }

    /// <summary>Creates a new FuncDoorRotating at the specified position</summary>
    public FuncDoorRotating(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "distance", Distance, 90);
        WriteProperty(sb, indent, "solidbsp", Solidbsp, Solidbsp.VPhysics);
        WriteProperty(sb, indent, "speed", Speed, 100);
        WriteProperty(sb, indent, "master", Master);
        WriteProperty(sb, indent, "noise1", Noise1);
        WriteProperty(sb, indent, "noise2", Noise2);
        WriteProperty(sb, indent, "startclosesound", Startclosesound);
        WriteProperty(sb, indent, "closesound", Closesound);
        WriteProperty(sb, indent, "wait", Wait, 4);
        WriteProperty(sb, indent, "lip", Lip, 0);
        WriteProperty(sb, indent, "dmg", Dmg, 0);
        WriteProperty(sb, indent, "forceclosed", Forceclosed, StartDisabled.No);
        WriteProperty(sb, indent, "ignoredebris", Ignoredebris, StartDisabled.No);
        WriteProperty(sb, indent, "message", Message);
        WriteProperty(sb, indent, "health", Health, 0);
        WriteProperty(sb, indent, "locked_sound", LockedSound);
        WriteProperty(sb, indent, "unlocked_sound", UnlockedSound);
        WriteProperty(sb, indent, "spawnpos", Spawnpos, Spawnpos.Closed);
        WriteProperty(sb, indent, "locked_sentence", LockedSentence, LockedSentence.None);
        WriteProperty(sb, indent, "unlocked_sentence", UnlockedSentence, UnlockedSentence.None);
        WriteProperty(sb, indent, "_minlight", Minlight);
        WriteProperty(sb, indent, "loopmovesound", Loopmovesound, StartDisabled.No);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        WriteProperty(sb, indent, "globalname", Globalname);
        WriteProperty(sb, indent, "disableshadows", Disableshadows, StartDisabled.No);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
