// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Base minigame
/// </summary>
public partial class TfBaseMinigame : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_base_minigame";

    /// <summary>
    /// The name of the spawnpoints for RED for this minigame
    /// </summary>
    public string? RedSpawn { get; set; }

    /// <summary>
    /// The name of the spawnpoints for BLUE for this minigame
    /// </summary>
    public string? BlueSpawn { get; set; }

    /// <summary>
    /// If Yes, allowed to be chosen when told to go to a random minigame
    /// </summary>
    public CtfOvertime InRandomPool { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// When a team hits this score, the On&lt;Team&gt;HitMaxScore output will be fired
    /// </summary>
    public int MaxScore { get; set; } = 5;

    /// <summary>
    /// Res file to use for this minigame
    /// </summary>
    public string? HudResFile { get; set; }

    /// <summary>
    /// Sound file to play when your team scores a point
    /// </summary>
    public string? YourTeamScoreSound { get; set; }

    /// <summary>
    /// Sound file to play when the enemy team scores a point
    /// </summary>
    public string? EnemyTeamScoreSound { get; set; }

    /// <summary>
    /// What to use for scoring
    /// </summary>
    public ScoreType ScoreType { get; set; } = ScoreType.Points;

    /// <summary>
    /// Time til sudden death starts (-1 for sudden death)
    /// </summary>
    public float SuddenDeathTime { get; set; } = -1f;

    /// <summary>Creates a new TfBaseMinigame</summary>
    public TfBaseMinigame() { }

    /// <summary>Creates a new TfBaseMinigame at the specified position</summary>
    public TfBaseMinigame(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "RedSpawn", RedSpawn);
        WriteProperty(sb, indent, "BlueSpawn", BlueSpawn);
        WriteProperty(sb, indent, "InRandomPool", InRandomPool, CtfOvertime.Yes);
        WriteProperty(sb, indent, "MaxScore", MaxScore, 5);
        WriteProperty(sb, indent, "hud_res_file", HudResFile);
        WriteProperty(sb, indent, "your_team_score_sound", YourTeamScoreSound);
        WriteProperty(sb, indent, "enemy_team_score_sound", EnemyTeamScoreSound);
        WriteProperty(sb, indent, "ScoreType", ScoreType, ScoreType.Points);
        WriteProperty(sb, indent, "SuddenDeathTime", SuddenDeathTime, -1f);
    }
}
