// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// This entity marks the spawn point for Team Fortress players.
/// </summary>
public partial class InfoPlayerTeamspawn : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "info_player_teamspawn";

    /// <summary>
    /// The team_control_point associated with this spawn. Ownership of control points will control this spawn point's enabled state.
    /// </summary>
    public string? Controlpoint { get; set; }

    /// <summary>
    /// How the game decides when a player can spawn here.  Triggered mode will only allow players sent via a trigger_player_respawn_override (in which case this spawn must be named, and match the trigger).
    /// </summary>
    public SpawnMode SpawnMode { get; set; } = SpawnMode.Normal;

    /// <summary>
    /// Blue spawn point when the associated round is being played.
    /// </summary>
    public string? RoundBluespawn { get; set; }

    /// <summary>
    /// Red spawn point when the associated round is being played.
    /// </summary>
    public string? RoundRedspawn { get; set; }

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>
    /// Determines whether this location is used for the match summary
    /// </summary>
    public MatchSummary MatchSummary { get; set; } = MatchSummary.NotValid;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Scout</summary>
    public bool Scout
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Sniper</summary>
    public bool Sniper
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Soldier</summary>
    public bool Soldier
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Demoman</summary>
    public bool Demoman
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Medic</summary>
    public bool Medic
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>Heavyweapons</summary>
    public bool Heavyweapons
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Pyro</summary>
    public bool Pyro
    {
        get => (SpawnFlags & 64) != 0;
        set => SpawnFlags = value ? SpawnFlags | 64 : SpawnFlags & ~64;
    }

    /// <summary>Spy</summary>
    public bool Spy
    {
        get => (SpawnFlags & 128) != 0;
        set => SpawnFlags = value ? SpawnFlags | 128 : SpawnFlags & ~128;
    }

    /// <summary>Engineer</summary>
    public bool Engineer
    {
        get => (SpawnFlags & 256) != 0;
        set => SpawnFlags = value ? SpawnFlags | 256 : SpawnFlags & ~256;
    }

    /// <summary>Creates a new InfoPlayerTeamspawn</summary>
    public InfoPlayerTeamspawn() { }

    /// <summary>Creates a new InfoPlayerTeamspawn at the specified position</summary>
    public InfoPlayerTeamspawn(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new InfoPlayerTeamspawn at the specified position with team</summary>
    public InfoPlayerTeamspawn(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <summary>Creates a new InfoPlayerTeamspawn with position, team, and control point</summary>
    public InfoPlayerTeamspawn(Vector3 origin, Team team, string? controlPoint) : base(origin)
    {
        TeamNum = team;
        Controlpoint = controlPoint;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "controlpoint", Controlpoint);
        WriteProperty(sb, indent, "SpawnMode", SpawnMode, SpawnMode.Normal);
        WriteProperty(sb, indent, "round_bluespawn", RoundBluespawn);
        WriteProperty(sb, indent, "round_redspawn", RoundRedspawn);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
        WriteProperty(sb, indent, "MatchSummary", MatchSummary, MatchSummary.NotValid);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
