// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Round Timer. Timer starts paused by default.
/// </summary>
public partial class TeamRoundTimer : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "team_round_timer";

    /// <summary>
    /// Initial timer length.
    /// </summary>
    public int TimerLength { get; set; } = 600;

    /// <summary>
    /// Maximum timer length (0 = no max). This value is used to ensure the timer never goes above this value when SetTime and AddTime are used.
    /// </summary>
    public int MaxLength { get; set; } = 0;

    /// <summary>
    /// Should the timer start paused? (will need to send a Resume input to start the timer if this is set).
    /// </summary>
    public CtfOvertime StartPaused { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Should we show how much time is remaining.  If no, this will display how much time has passed.
    /// </summary>
    public CtfOvertime ShowTimeRemaining { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Length of setup time before the round begins and the timer starts to countdown the normal time. (0 = no setup time)  Setup time is run at the beginning of every round before the normal time begins.
    /// </summary>
    public int SetupLength { get; set; } = 0;

    /// <summary>
    /// Reset the timer time after a round restart.  This is not the setup time, but the normal round time.
    /// </summary>
    public CtfOvertime ResetTime { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Let the timer automatically count down the end of a round.
    /// </summary>
    public CtfOvertime AutoCountdown { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Note: You can only show one timer in the HUD at a time.
    /// </summary>
    public CtfOvertime ShowInHud { get; set; } = CtfOvertime.Yes;

    /// <summary>Creates a new TeamRoundTimer</summary>
    public TeamRoundTimer() { }

    /// <summary>Creates a new TeamRoundTimer at the specified position</summary>
    public TeamRoundTimer(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "timer_length", TimerLength, 600);
        WriteProperty(sb, indent, "max_length", MaxLength, 0);
        WriteProperty(sb, indent, "start_paused", StartPaused, CtfOvertime.Yes);
        WriteProperty(sb, indent, "show_time_remaining", ShowTimeRemaining, CtfOvertime.Yes);
        WriteProperty(sb, indent, "setup_length", SetupLength, 0);
        WriteProperty(sb, indent, "reset_time", ResetTime, CtfOvertime.No);
        WriteProperty(sb, indent, "auto_countdown", AutoCountdown, CtfOvertime.Yes);
        WriteProperty(sb, indent, "show_in_hud", ShowInHud, CtfOvertime.Yes);
    }
}
