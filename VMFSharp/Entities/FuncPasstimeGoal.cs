// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Players or passtime balls that touch this will cause a score for whichever team touches it. You can limit which teams are allowed to touch it.
/// </summary>
public partial class FuncPasstimeGoal : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_passtime_goal";

    /// <summary>
    /// How many points the team gets for scoring here.
    /// </summary>
    public float Points { get; set; } = 1f;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Scoring here wins the game</summary>
    public bool ScoringHereWinsTheGame
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>DO NOT let the ball score here</summary>
    public bool DONOTLetTheBallScoreHere
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Let ball-carrying players score here</summary>
    public bool LetBallCarryingPlayersScoreHere
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Show special locked status on HUD</summary>
    public bool ShowSpecialLockedStatusOnHUD
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Creates a new FuncPasstimeGoal</summary>
    public FuncPasstimeGoal() { }

    /// <summary>Creates a new FuncPasstimeGoal at the specified position</summary>
    public FuncPasstimeGoal(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncPasstimeGoal at the specified position with team</summary>
    public FuncPasstimeGoal(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "points", Points, 1f);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
