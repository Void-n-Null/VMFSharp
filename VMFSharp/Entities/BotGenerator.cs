// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity spawns &lt;count&gt; TFBots every &lt;interval&gt; seconds, with at most &lt;maxActive&gt; active at once
/// </summary>
public partial class BotGenerator : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_generator";

    /// <summary>
    /// Team
    /// </summary>
    public Team_6 Team { get; set; } = Team_6.Any;

    /// <summary>
    /// Class
    /// </summary>
    public TFClass_7 Class { get; set; } = TFClass_7.Any;

    /// <summary>
    /// Number of TFBots to spawn over the lifetime of this bot generator.
    /// </summary>
    public int Count { get; set; } = 1;

    /// <summary>
    /// Maximum number of active TFBots spawned at any given time from this generator.
    /// </summary>
    public int MaxActive { get; set; } = 1;

    /// <summary>
    /// Time (in seconds) between spawns
    /// </summary>
    public float Interval { get; set; } = 0f;

    /// <summary>
    /// Put the name of a bot_action_point here to tell the spawned bot to move there.
    /// </summary>
    public string? ActionPoint { get; set; }

    /// <summary>
    /// Initial command to give this bot, if any.
    /// </summary>
    public InitialCommand InitialCommand { get; set; } = InitialCommand.GoToSpecifiedActionPoint;

    /// <summary>
    /// Newly generated TFBots will suppress their fire if this is set.
    /// </summary>
    public CtfOvertime SuppressFire { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Newly generated TFBots will not dodge if this is set.
    /// </summary>
    public CtfOvertime DisableDodge { get; set; } = CtfOvertime.No;

    /// <summary>
    /// When a TFBot dies, they will either respawn like a normal player, remove themselves, or move to the spectator team.
    /// </summary>
    public ActionOnDeath ActionOnDeath { get; set; } = ActionOnDeath.RemoveSelf;

    /// <summary>
    /// TFBots will move to the Spectator team on death.  Use this as a pooling mechanism
    /// </summary>
    public CtfOvertime SpectateOnDeath { get; set; } = CtfOvertime.No;

    /// <summary>
    /// TFBots will use their team spawn point, instead of this point if this is set.
    /// </summary>
    public CtfOvertime UseTeamSpawnPoint { get; set; } = CtfOvertime.No;

    /// <summary>
    /// If set, any buildings (sentries, sappers, etc) built by bots from this generator will not be destroyed when their owners are removed.
    /// </summary>
    public CtfOvertime RetainBuildings { get; set; } = CtfOvertime.No;

    /// <summary>
    /// The skill level of bots created by this generator.
    /// </summary>
    public BotDifficulty Difficulty { get; set; } = BotDifficulty.Easy;

    /// <summary>
    /// If this is set, you must use the SpawnBot input to have any bots spawn
    /// </summary>
    public CtfOvertime SpawnOnlyWhenTriggered { get; set; } = CtfOvertime.No;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Spawned Bots Ignore Enemy Scouts</summary>
    public bool SpawnedBotsIgnoreEnemyScouts
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Spawned Bots Ignore Enemy Soldiers</summary>
    public bool SpawnedBotsIgnoreEnemySoldiers
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Spawned Bots Ignore Enemy Pyros</summary>
    public bool SpawnedBotsIgnoreEnemyPyros
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Spawned Bots Ignore Enemy Demomen</summary>
    public bool SpawnedBotsIgnoreEnemyDemomen
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Spawned Bots Ignore Enemy Heavies</summary>
    public bool SpawnedBotsIgnoreEnemyHeavies
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>Spawned Bots Ignore Enemy Medics</summary>
    public bool SpawnedBotsIgnoreEnemyMedics
    {
        get => (SpawnFlags & 32) != 0;
        set => SpawnFlags = value ? SpawnFlags | 32 : SpawnFlags & ~32;
    }

    /// <summary>Spawned Bots Ignore Enemy Engineers</summary>
    public bool SpawnedBotsIgnoreEnemyEngineers
    {
        get => (SpawnFlags & 64) != 0;
        set => SpawnFlags = value ? SpawnFlags | 64 : SpawnFlags & ~64;
    }

    /// <summary>Spawned Bots Ignore Enemy Snipers</summary>
    public bool SpawnedBotsIgnoreEnemySnipers
    {
        get => (SpawnFlags & 128) != 0;
        set => SpawnFlags = value ? SpawnFlags | 128 : SpawnFlags & ~128;
    }

    /// <summary>Spawned Bots Ignore Enemy Spies</summary>
    public bool SpawnedBotsIgnoreEnemySpies
    {
        get => (SpawnFlags & 256) != 0;
        set => SpawnFlags = value ? SpawnFlags | 256 : SpawnFlags & ~256;
    }

    /// <summary>Spawned Bots Ignore Enemy Sentry Guns</summary>
    public bool SpawnedBotsIgnoreEnemySentryGuns
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Spawned Bots Ignore Scenario Goals</summary>
    public bool SpawnedBotsIgnoreScenarioGoals
    {
        get => (SpawnFlags & 1024) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1024 : SpawnFlags & ~1024;
    }

    /// <summary>Creates a new BotGenerator</summary>
    public BotGenerator() { }

    /// <summary>Creates a new BotGenerator at the specified position</summary>
    public BotGenerator(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotGenerator at the specified position with team</summary>
    public BotGenerator(Vector3 origin, Team_6 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "team", Team, Team_6.Any);
        WriteProperty(sb, indent, "class", Class, TFClass_7.Any);
        WriteProperty(sb, indent, "count", Count, 1);
        WriteProperty(sb, indent, "maxActive", MaxActive, 1);
        WriteProperty(sb, indent, "interval", Interval, 0f);
        WriteProperty(sb, indent, "action_point", ActionPoint);
        WriteProperty(sb, indent, "initial_command", InitialCommand);
        WriteProperty(sb, indent, "suppressFire", SuppressFire, CtfOvertime.No);
        WriteProperty(sb, indent, "disableDodge", DisableDodge, CtfOvertime.No);
        WriteProperty(sb, indent, "actionOnDeath", ActionOnDeath, ActionOnDeath.RemoveSelf);
        WriteProperty(sb, indent, "spectateOnDeath", SpectateOnDeath, CtfOvertime.No);
        WriteProperty(sb, indent, "useTeamSpawnPoint", UseTeamSpawnPoint, CtfOvertime.No);
        WriteProperty(sb, indent, "retainBuildings", RetainBuildings, CtfOvertime.No);
        WriteProperty(sb, indent, "difficulty", Difficulty, BotDifficulty.Easy);
        WriteProperty(sb, indent, "spawnOnlyWhenTriggered", SpawnOnlyWhenTriggered, CtfOvertime.No);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
