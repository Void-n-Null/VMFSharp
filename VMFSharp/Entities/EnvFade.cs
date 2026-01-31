// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that controls screen fades.
/// </summary>
public partial class EnvFade : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_fade";

    /// <summary>
    /// The time that it will take to fade the screen in or out.
    /// </summary>
    public string? Duration { get; set; } = "2";

    /// <summary>
    /// The time to hold the faded in/out state.
    /// </summary>
    public string? Holdtime { get; set; } = "0";

    /// <summary>
    /// Alpha of the fade, where 0 = fully transparent and 255 = fully opaque.
    /// </summary>
    public int Renderamt { get; set; } = 255;

    /// <summary>
    /// Fade Color (R G B)
    /// </summary>
    public SourceColor Rendercolor { get; set; } = new SourceColor(0, 0, 0);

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

    /// <summary>Fade From</summary>
    public bool FadeFrom
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Modulate</summary>
    public bool Modulate
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Stay Out</summary>
    public bool StayOut
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Creates a new EnvFade</summary>
    public EnvFade() { }

    /// <summary>Creates a new EnvFade at the specified position</summary>
    public EnvFade(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "duration", Duration);
        WriteProperty(sb, indent, "holdtime", Holdtime);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
