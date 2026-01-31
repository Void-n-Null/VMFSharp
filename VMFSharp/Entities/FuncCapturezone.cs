// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF flag capture zone (set Team to 'any' for Territory Control maps).
/// </summary>
public partial class FuncCapturezone : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_capturezone";

    /// <summary>
    /// Used for Attack/Defend and Territory Control maps ONLY. This is ignored for CTF maps. Set this value to the Capture Point number for this entity.
    /// </summary>
    public int Capturepoint { get; set; } = 1;

    /// <summary>
    /// Only used on Player Destruction maps, this is the default number of seconds between captures when the player is touching the area.
    /// </summary>
    public float CaptureDelay { get; set; } = 1.1f;

    /// <summary>
    /// Only used on Player Destruction maps, this is amount of time to reduce the Capture Delay per player on the server.
    /// </summary>
    public float CaptureDelayOffset { get; set; } = 0.025f;

    /// <summary>
    /// Only used on Player Destruction maps, this determines whether multiple teams in the zone will block each other from captures.
    /// </summary>
    public CtfOvertime ShouldBlock { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncCapturezone</summary>
    public FuncCapturezone() { }

    /// <summary>Creates a new FuncCapturezone at the specified position</summary>
    public FuncCapturezone(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncCapturezone at the specified position with team</summary>
    public FuncCapturezone(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "capturepoint", Capturepoint, 1);
        WriteProperty(sb, indent, "capture_delay", CaptureDelay, 1.1f);
        WriteProperty(sb, indent, "capture_delay_offset", CaptureDelayOffset, 0.025f);
        WriteProperty(sb, indent, "shouldBlock", ShouldBlock, CtfOvertime.Yes);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
