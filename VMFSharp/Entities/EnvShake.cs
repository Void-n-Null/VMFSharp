// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity to control screen shake on players.
/// </summary>
public partial class EnvShake : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_shake";

    /// <summary>
    /// The amount of noise in the screen shake. Should be a range between 0 and 16.
    /// </summary>
    public float Amplitude { get; set; } = 4f;

    /// <summary>
    /// The radius around this entity in which to affect players.
    /// </summary>
    public float Radius { get; set; } = 500f;

    /// <summary>
    /// The length of time in which to shake the player's screens.
    /// </summary>
    public float Duration { get; set; } = 1f;

    /// <summary>
    /// The frequency used to apply the screen shake. Should be a value between 0 and 255, where 0.1 = jerk, and 255.0 = rumble.
    /// </summary>
    public float Frequency { get; set; } = 2.5f;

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

    /// <summary>GlobalShake</summary>
    public bool GlobalShake
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>In Air</summary>
    public bool InAir
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Physics</summary>
    public bool Physics
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Ropes</summary>
    public bool Ropes
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>DON'T shake view (for shaking ropes or physics only)</summary>
    public bool DONTShakeViewForShakingRopesOrPhysicsOnly
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>DON'T Rumble Controller</summary>
    public bool DONTRumbleController
    {
        get => (SpawnFlags & 64) != 0;
        set => SpawnFlags = value ? SpawnFlags | 64 : SpawnFlags & ~64;
    }

    /// <summary>Creates a new EnvShake</summary>
    public EnvShake() { }

    /// <summary>Creates a new EnvShake at the specified position</summary>
    public EnvShake(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "amplitude", Amplitude, 4f);
        WriteProperty(sb, indent, "radius", Radius, 500f);
        WriteProperty(sb, indent, "duration", Duration, 1f);
        WriteProperty(sb, indent, "frequency", Frequency, 2.5f);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
