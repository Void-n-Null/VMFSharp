// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Robot Destruction Entity. This is used to detect a Robot Destruction map.
/// </summary>
public partial class TfLogicRobotDestruction : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_robot_destruction";

    /// <summary>
    /// How often a robot should score a point while hacking.
    /// </summary>
    public float ScoreInterval { get; set; } = 1f;

    /// <summary>
    /// How much faster the losing team will respawn per bot difference.
    /// </summary>
    public float LoserRespawnBonusPerBot { get; set; } = 0f;

    /// <summary>
    /// Respawn times for Red
    /// </summary>
    public float RedRespawnTime { get; set; } = 10f;

    /// <summary>
    /// Respawn times for Blue
    /// </summary>
    public float BlueRespawnTime { get; set; } = 10f;

    /// <summary>
    /// The number of points a team must get to unlock their win condition.
    /// </summary>
    public int MaxPoints { get; set; } = 200;

    /// <summary>
    /// The amount of time from after max score is reached a team will win.
    /// </summary>
    public float FinaleLength { get; set; } = 30f;

    /// <summary>
    /// What res file to use for the HUD
    /// </summary>
    public string? ResFile { get; set; } = "resource/UI/HudObjectiveRobotDestruction.res";

    /// <summary>Creates a new TfLogicRobotDestruction</summary>
    public TfLogicRobotDestruction() { }

    /// <summary>Creates a new TfLogicRobotDestruction at the specified position</summary>
    public TfLogicRobotDestruction(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "score_interval", ScoreInterval, 1f);
        WriteProperty(sb, indent, "loser_respawn_bonus_per_bot", LoserRespawnBonusPerBot, 0f);
        WriteProperty(sb, indent, "red_respawn_time", RedRespawnTime, 10f);
        WriteProperty(sb, indent, "blue_respawn_time", BlueRespawnTime, 10f);
        WriteProperty(sb, indent, "max_points", MaxPoints, 200);
        WriteProperty(sb, indent, "finale_length", FinaleLength, 30f);
        WriteProperty(sb, indent, "res_file", ResFile);
    }
}
