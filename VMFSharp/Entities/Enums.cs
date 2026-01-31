// Auto-generated from FGD file
namespace VMFSharp.Entities;

/// <summary>
/// FGD choices enum
/// </summary>
public enum HudType
{
    /// <summary>Default</summary>
    Default = 0,
    /// <summary>CTF HUD</summary>
    CTFHUD = 1,
    /// <summary>CP HUD</summary>
    CPHUD = 2,
    /// <summary>Payload HUD</summary>
    PayloadHUD = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum CtfOvertime
{
    /// <summary>No</summary>
    No = 0,
    /// <summary>Yes</summary>
    Yes = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum SpawnMode
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Triggered</summary>
    Triggered = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team
{
    /// <summary>Any</summary>
    Any = 0,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum MatchSummary
{
    /// <summary>Not Valid</summary>
    NotValid = 0,
    /// <summary>Loser</summary>
    Loser = 1,
    /// <summary>Winner</summary>
    Winner = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum NeutralType
{
    /// <summary>Never</summary>
    Never = 0,
    /// <summary>Default (30 seconds)</summary>
    Default30Seconds = 1,
    /// <summary>Half of the Return Time.</summary>
    HalfOfTheReturnTime = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ScoringType
{
    /// <summary>Increment score</summary>
    IncrementScore = 0,
    /// <summary>Increment capture count</summary>
    IncrementCaptureCount = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TrailEffect
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>All Effects</summary>
    AllEffects = 1,
    /// <summary>Paper Trail Only</summary>
    PaperTrailOnly = 2,
    /// <summary>Color Trail Only</summary>
    ColorTrailOnly = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum GameType
{
    /// <summary>CTF</summary>
    CTF = 0,
    /// <summary>Attack/Defend</summary>
    AttackDefend = 1,
    /// <summary>Territory Control</summary>
    TerritoryControl = 2,
    /// <summary>Invade</summary>
    Invade = 3,
    /// <summary>Resource Control</summary>
    ResourceControl = 4,
    /// <summary>Robot Destruction</summary>
    RobotDestruction = 5,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team_1
{
    /// <summary>None (Sudden Death)</summary>
    NoneSuddenDeath = 0,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Tier
{
    /// <summary>Common</summary>
    Common = 0,
    /// <summary>Rare</summary>
    Rare = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team_2
{
    /// <summary>Everyone</summary>
    Everyone = -2,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum WeaponSlot
{
    /// <summary>Primary</summary>
    Primary = 0,
    /// <summary>Secondary</summary>
    Secondary = 1,
    /// <summary>Melee</summary>
    Melee = 2,
    /// <summary>Grenade</summary>
    Grenade = 3,
    /// <summary>Building</summary>
    Building = 4,
    /// <summary>PDA</summary>
    PDA = 5,
    /// <summary>Item 1</summary>
    Item1 = 6,
    /// <summary>Item 2</summary>
    Item2 = 7,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TFCondition
{
    /// <summary>TF_COND_INVALID</summary>
    TF_COND_INVALID = -1,
    /// <summary>TF_COND_AIMING</summary>
    TF_COND_AIMING = 0,
    /// <summary>TF_COND_ZOOMED</summary>
    TF_COND_ZOOMED = 1,
    /// <summary>TF_COND_DISGUISING</summary>
    TF_COND_DISGUISING = 2,
    /// <summary>TF_COND_DISGUISED</summary>
    TF_COND_DISGUISED = 3,
    /// <summary>TF_COND_STEALTHED</summary>
    TF_COND_STEALTHED = 4,
    /// <summary>TF_COND_INVULNERABLE</summary>
    TF_COND_INVULNERABLE = 5,
    /// <summary>TF_COND_TELEPORTED</summary>
    TF_COND_TELEPORTED = 6,
    /// <summary>TF_COND_TAUNTING</summary>
    TF_COND_TAUNTING = 7,
    /// <summary>TF_COND_INVULNERABLE_WEARINGOFF</summary>
    TF_COND_INVULNERABLE_WEARINGOFF = 8,
    /// <summary>TF_COND_STEALTHED_BLINK</summary>
    TF_COND_STEALTHED_BLINK = 9,
    /// <summary>TF_COND_SELECTED_TO_TELEPORT</summary>
    TF_COND_SELECTED_TO_TELEPORT = 10,
    /// <summary>TF_COND_CRITBOOSTED</summary>
    TF_COND_CRITBOOSTED = 11,
    /// <summary>TF_COND_TMPDAMAGEBONUS</summary>
    TF_COND_TMPDAMAGEBONUS = 12,
    /// <summary>TF_COND_FEIGN_DEATH</summary>
    TF_COND_FEIGN_DEATH = 13,
    /// <summary>TF_COND_PHASE</summary>
    TF_COND_PHASE = 14,
    /// <summary>TF_COND_STUNNED</summary>
    TF_COND_STUNNED = 15,
    /// <summary>TF_COND_OFFENSEBUFF</summary>
    TF_COND_OFFENSEBUFF = 16,
    /// <summary>TF_COND_SHIELD_CHARGE</summary>
    TF_COND_SHIELD_CHARGE = 17,
    /// <summary>TF_COND_DEMO_BUFF</summary>
    TF_COND_DEMO_BUFF = 18,
    /// <summary>TF_COND_ENERGY_BUFF</summary>
    TF_COND_ENERGY_BUFF = 19,
    /// <summary>TF_COND_RADIUSHEAL</summary>
    TF_COND_RADIUSHEAL = 20,
    /// <summary>TF_COND_HEALTH_BUFF</summary>
    TF_COND_HEALTH_BUFF = 21,
    /// <summary>TF_COND_BURNING</summary>
    TF_COND_BURNING = 22,
    /// <summary>TF_COND_HEALTH_OVERHEALED</summary>
    TF_COND_HEALTH_OVERHEALED = 23,
    /// <summary>TF_COND_URINE</summary>
    TF_COND_URINE = 24,
    /// <summary>TF_COND_BLEEDING</summary>
    TF_COND_BLEEDING = 25,
    /// <summary>TF_COND_DEFENSEBUFF</summary>
    TF_COND_DEFENSEBUFF = 26,
    /// <summary>TF_COND_MAD_MILK</summary>
    TF_COND_MAD_MILK = 27,
    /// <summary>TF_COND_MEGAHEAL</summary>
    TF_COND_MEGAHEAL = 28,
    /// <summary>TF_COND_REGENONDAMAGEBUFF</summary>
    TF_COND_REGENONDAMAGEBUFF = 29,
    /// <summary>TF_COND_MARKEDFORDEATH</summary>
    TF_COND_MARKEDFORDEATH = 30,
    /// <summary>TF_COND_NOHEALINGDAMAGEBUFF</summary>
    TF_COND_NOHEALINGDAMAGEBUFF = 31,
    /// <summary>TF_COND_SPEED_BOOST</summary>
    TF_COND_SPEED_BOOST = 32,
    /// <summary>TF_COND_CRITBOOSTED_PUMPKIN</summary>
    TF_COND_CRITBOOSTED_PUMPKIN = 33,
    /// <summary>TF_COND_CRITBOOSTED_USER_BUFF</summary>
    TF_COND_CRITBOOSTED_USER_BUFF = 34,
    /// <summary>TF_COND_CRITBOOSTED_DEMO_CHARGE</summary>
    TF_COND_CRITBOOSTED_DEMO_CHARGE = 35,
    /// <summary>TF_COND_CRITBOOSTED_HYPE</summary>
    TF_COND_CRITBOOSTED_HYPE = 36,
    /// <summary>TF_COND_CRITBOOSTED_FIRST_BLOOD</summary>
    TF_COND_CRITBOOSTED_FIRST_BLOOD = 37,
    /// <summary>TF_COND_CRITBOOSTED_BONUS_TIME</summary>
    TF_COND_CRITBOOSTED_BONUS_TIME = 38,
    /// <summary>TF_COND_CRITBOOSTED_CTF_CAPTURE</summary>
    TF_COND_CRITBOOSTED_CTF_CAPTURE = 39,
    /// <summary>TF_COND_CRITBOOSTED_ON_KILL</summary>
    TF_COND_CRITBOOSTED_ON_KILL = 40,
    /// <summary>TF_COND_CANNOT_SWITCH_FROM_MELEE</summary>
    TF_COND_CANNOT_SWITCH_FROM_MELEE = 41,
    /// <summary>TF_COND_DEFENSEBUFF_NO_CRIT_BLOCK</summary>
    TF_COND_DEFENSEBUFF_NO_CRIT_BLOCK = 42,
    /// <summary>TF_COND_REPROGRAMMED</summary>
    TF_COND_REPROGRAMMED = 43,
    /// <summary>TF_COND_CRITBOOSTED_RAGE_BUFF</summary>
    TF_COND_CRITBOOSTED_RAGE_BUFF = 44,
    /// <summary>TF_COND_DEFENSEBUFF_HIGH</summary>
    TF_COND_DEFENSEBUFF_HIGH = 45,
    /// <summary>TF_COND_SNIPERCHARGE_RAGE_BUFF</summary>
    TF_COND_SNIPERCHARGE_RAGE_BUFF = 46,
    /// <summary>TF_COND_DISGUISE_WEARINGOFF</summary>
    TF_COND_DISGUISE_WEARINGOFF = 47,
    /// <summary>TF_COND_MARKEDFORDEATH_SILENT</summary>
    TF_COND_MARKEDFORDEATH_SILENT = 48,
    /// <summary>TF_COND_DISGUISED_AS_DISPENSER</summary>
    TF_COND_DISGUISED_AS_DISPENSER = 49,
    /// <summary>TF_COND_SAPPED</summary>
    TF_COND_SAPPED = 50,
    /// <summary>TF_COND_INVULNERABLE_HIDE_UNLESS_DAMAGED</summary>
    TF_COND_INVULNERABLE_HIDE_UNLESS_DAMAGED = 51,
    /// <summary>TF_COND_INVULNERABLE_USER_BUFF</summary>
    TF_COND_INVULNERABLE_USER_BUFF = 52,
    /// <summary>TF_COND_HALLOWEEN_BOMB_HEAD</summary>
    TF_COND_HALLOWEEN_BOMB_HEAD = 53,
    /// <summary>TF_COND_HALLOWEEN_THRILLER</summary>
    TF_COND_HALLOWEEN_THRILLER = 54,
    /// <summary>TF_COND_RADIUSHEAL_ON_DAMAGE</summary>
    TF_COND_RADIUSHEAL_ON_DAMAGE = 55,
    /// <summary>TF_COND_CRITBOOSTED_CARD_EFFECT</summary>
    TF_COND_CRITBOOSTED_CARD_EFFECT = 56,
    /// <summary>TF_COND_INVULNERABLE_CARD_EFFECT</summary>
    TF_COND_INVULNERABLE_CARD_EFFECT = 57,
    /// <summary>TF_COND_MEDIGUN_UBER_BULLET_RESIST</summary>
    TF_COND_MEDIGUN_UBER_BULLET_RESIST = 58,
    /// <summary>TF_COND_MEDIGUN_UBER_BLAST_RESIST</summary>
    TF_COND_MEDIGUN_UBER_BLAST_RESIST = 59,
    /// <summary>TF_COND_MEDIGUN_UBER_FIRE_RESIST</summary>
    TF_COND_MEDIGUN_UBER_FIRE_RESIST = 60,
    /// <summary>TF_COND_MEDIGUN_SMALL_BULLET_RESIST</summary>
    TF_COND_MEDIGUN_SMALL_BULLET_RESIST = 61,
    /// <summary>TF_COND_MEDIGUN_SMALL_BLAST_RESIST</summary>
    TF_COND_MEDIGUN_SMALL_BLAST_RESIST = 62,
    /// <summary>TF_COND_MEDIGUN_SMALL_FIRE_RESIST</summary>
    TF_COND_MEDIGUN_SMALL_FIRE_RESIST = 63,
    /// <summary>TF_COND_STEALTHED_USER_BUFF</summary>
    TF_COND_STEALTHED_USER_BUFF = 64,
    /// <summary>TF_COND_MEDIGUN_DEBUFF</summary>
    TF_COND_MEDIGUN_DEBUFF = 65,
    /// <summary>TF_COND_STEALTHED_USER_BUFF_FADING</summary>
    TF_COND_STEALTHED_USER_BUFF_FADING = 66,
    /// <summary>TF_COND_BULLET_IMMUNE</summary>
    TF_COND_BULLET_IMMUNE = 67,
    /// <summary>TF_COND_BLAST_IMMUNE</summary>
    TF_COND_BLAST_IMMUNE = 68,
    /// <summary>TF_COND_FIRE_IMMUNE</summary>
    TF_COND_FIRE_IMMUNE = 69,
    /// <summary>TF_COND_PREVENT_DEATH</summary>
    TF_COND_PREVENT_DEATH = 70,
    /// <summary>TF_COND_MVM_BOT_STUN_RADIOWAVE</summary>
    TF_COND_MVM_BOT_STUN_RADIOWAVE = 71,
    /// <summary>TF_COND_HALLOWEEN_SPEED_BOOST</summary>
    TF_COND_HALLOWEEN_SPEED_BOOST = 72,
    /// <summary>TF_COND_HALLOWEEN_QUICK_HEAL</summary>
    TF_COND_HALLOWEEN_QUICK_HEAL = 73,
    /// <summary>TF_COND_HALLOWEEN_GIANT</summary>
    TF_COND_HALLOWEEN_GIANT = 74,
    /// <summary>TF_COND_HALLOWEEN_TINY</summary>
    TF_COND_HALLOWEEN_TINY = 75,
    /// <summary>TF_COND_HALLOWEEN_IN_HELL</summary>
    TF_COND_HALLOWEEN_IN_HELL = 76,
    /// <summary>TF_COND_HALLOWEEN_GHOST_MODE</summary>
    TF_COND_HALLOWEEN_GHOST_MODE = 77,
    /// <summary>TF_COND_MINICRITBOOSTED_ON_KILL</summary>
    TF_COND_MINICRITBOOSTED_ON_KILL = 78,
    /// <summary>TF_COND_OBSCURED_SMOKE</summary>
    TF_COND_OBSCURED_SMOKE = 79,
    /// <summary>TF_COND_PARACHUTE_DEPLOYED</summary>
    TF_COND_PARACHUTE_DEPLOYED = 80,
    /// <summary>TF_COND_BLASTJUMPING</summary>
    TF_COND_BLASTJUMPING = 81,
    /// <summary>TF_COND_HALLOWEEN_KART</summary>
    TF_COND_HALLOWEEN_KART = 82,
    /// <summary>TF_COND_HALLOWEEN_KART_DASH</summary>
    TF_COND_HALLOWEEN_KART_DASH = 83,
    /// <summary>TF_COND_BALLOON_HEAD</summary>
    TF_COND_BALLOON_HEAD = 84,
    /// <summary>TF_COND_MELEE_ONLY</summary>
    TF_COND_MELEE_ONLY = 85,
    /// <summary>TF_COND_SWIMMING_CURSE</summary>
    TF_COND_SWIMMING_CURSE = 86,
    /// <summary>TF_COND_FREEZE_INPUT</summary>
    TF_COND_FREEZE_INPUT = 87,
    /// <summary>TF_COND_HALLOWEEN_KART_CAGE</summary>
    TF_COND_HALLOWEEN_KART_CAGE = 88,
    /// <summary>TF_COND_RUNE_STRENGTH</summary>
    TF_COND_RUNE_STRENGTH = 90,
    /// <summary>TF_COND_RUNE_HASTE</summary>
    TF_COND_RUNE_HASTE = 91,
    /// <summary>TF_COND_RUNE_REGEN</summary>
    TF_COND_RUNE_REGEN = 92,
    /// <summary>TF_COND_RUNE_RESIST</summary>
    TF_COND_RUNE_RESIST = 93,
    /// <summary>TF_COND_RUNE_VAMPIRE</summary>
    TF_COND_RUNE_VAMPIRE = 94,
    /// <summary>TF_COND_RUNE_WARLOCK</summary>
    TF_COND_RUNE_WARLOCK = 95,
    /// <summary>TF_COND_RUNE_PRECISION</summary>
    TF_COND_RUNE_PRECISION = 96,
    /// <summary>TF_COND_RUNE_AGILITY</summary>
    TF_COND_RUNE_AGILITY = 97,
    /// <summary>TF_COND_GRAPPLINGHOOK</summary>
    TF_COND_GRAPPLINGHOOK = 98,
    /// <summary>TF_COND_GRAPPLINGHOOK_SAFEFALL</summary>
    TF_COND_GRAPPLINGHOOK_SAFEFALL = 99,
    /// <summary>TF_COND_GRAPPLINGHOOK_LATCHED</summary>
    TF_COND_GRAPPLINGHOOK_LATCHED = 100,
    /// <summary>TF_COND_GRAPPLINGHOOK_BLEEDING</summary>
    TF_COND_GRAPPLINGHOOK_BLEEDING = 101,
    /// <summary>TF_COND_AFTERBURN_IMMUNE</summary>
    TF_COND_AFTERBURN_IMMUNE = 102,
    /// <summary>TF_COND_RUNE_KNOCKOUT</summary>
    TF_COND_RUNE_KNOCKOUT = 103,
    /// <summary>TF_COND_RUNE_IMBALANCE</summary>
    TF_COND_RUNE_IMBALANCE = 104,
    /// <summary>TF_COND_CRITBOOSTED_RUNE_TEMP</summary>
    TF_COND_CRITBOOSTED_RUNE_TEMP = 105,
    /// <summary>TF_COND_PASSTIME_INTERCEPTION</summary>
    TF_COND_PASSTIME_INTERCEPTION = 106,
    /// <summary>TF_COND_SWIMMING_NO_EFFECTS</summary>
    TF_COND_SWIMMING_NO_EFFECTS = 107,
    /// <summary>TF_COND_PURGATORY</summary>
    TF_COND_PURGATORY = 108,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TFClass
{
    /// <summary>Scout</summary>
    Scout = 1,
    /// <summary>Sniper</summary>
    Sniper = 2,
    /// <summary>Soldier</summary>
    Soldier = 3,
    /// <summary>Demoman</summary>
    Demoman = 4,
    /// <summary>Medic</summary>
    Medic = 5,
    /// <summary>Heavy</summary>
    Heavy = 6,
    /// <summary>Pyro</summary>
    Pyro = 7,
    /// <summary>Spy</summary>
    Spy = 8,
    /// <summary>Engineer</summary>
    Engineer = 9,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ObjectType
{
    /// <summary>Any</summary>
    Any = 0,
    /// <summary>Sentry</summary>
    Sentry = 1,
    /// <summary>Dispenser</summary>
    Dispenser = 2,
    /// <summary>Teleporter Entrance</summary>
    TeleporterEntrance = 3,
    /// <summary>Teleporter Exit</summary>
    TeleporterExit = 4,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Solidity
{
    /// <summary>Toggle</summary>
    Toggle = 0,
    /// <summary>Never Solid</summary>
    NeverSolid = 1,
    /// <summary>Always Solid</summary>
    AlwaysSolid = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team_3
{
    /// <summary>None (Shared)</summary>
    NoneShared = 0,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PointDefaultOwner
{
    /// <summary>Neither</summary>
    Neither = 0,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PointWarnOnCap
{
    /// <summary>Normal Announcements</summary>
    NormalAnnouncements = 0,
    /// <summary>Final Capture Point Warning</summary>
    FinalCapturePointWarning = 1,
    /// <summary>No Announcements</summary>
    NoAnnouncements = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum CprRestrictTeamCapWin
{
    /// <summary>Neither</summary>
    Neither = 0,
    /// <summary>Both</summary>
    Both = 1,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ScoreStyle
{
    /// <summary>Add team score for each round won</summary>
    AddTeamScoreForEachRoundWon = 0,
    /// <summary>Add team score for each captured point</summary>
    AddTeamScoreForEachCapturedPoint = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PlayAllRounds
{
    /// <summary>Changelevel normally</summary>
    ChangelevelNormally = 0,
    /// <summary>Only changelevel after all mini-rounds have been played to completion</summary>
    OnlyChangelevelAfterAllMiniRoundsHaveBeenPlayedToCompletion = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum DisplayToTeam
{
    /// <summary>Everyone</summary>
    Everyone = 0,
    /// <summary>Red Team Only</summary>
    RedTeamOnly = 2,
    /// <summary>Blue Team Only</summary>
    BlueTeamOnly = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Background
{
    /// <summary>Grey</summary>
    Grey = 0,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum UpgradeLevel
{
    /// <summary>Level 1</summary>
    Level1 = 0,
    /// <summary>Level 2</summary>
    Level2 = 1,
    /// <summary>Level 3</summary>
    Level3 = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team_4
{
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TeleporterType
{
    /// <summary>Entrance</summary>
    Entrance = 1,
    /// <summary>Exit</summary>
    Exit = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TFClass_5
{
    /// <summary>Random</summary>
    Random = 0,
    /// <summary>Scout</summary>
    Scout = 1,
    /// <summary>Sniper</summary>
    Sniper = 2,
    /// <summary>Soldier</summary>
    Soldier = 3,
    /// <summary>Demoman</summary>
    Demoman = 4,
    /// <summary>Medic</summary>
    Medic = 5,
    /// <summary>Heavy</summary>
    Heavy = 6,
    /// <summary>Pyro</summary>
    Pyro = 7,
    /// <summary>Spy</summary>
    Spy = 8,
    /// <summary>Engineer</summary>
    Engineer = 9,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum NextMap
{
    /// <summary>tr_dustbowl</summary>
    Tr_Dustbowl = 0 /* tr_dustbowl */,
    /// <summary>tr_target</summary>
    Tr_Target = 0 /* tr_target */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum RobotType
{
    /// <summary>Frustum</summary>
    Frustum = 0,
    /// <summary>Sphere</summary>
    Sphere = 1,
    /// <summary>King</summary>
    King = 2,
    /// <summary>Finale</summary>
    Finale = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum HolidayType
{
    /// <summary>None</summary>
    None = 1,
    /// <summary>Halloween</summary>
    Halloween = 2,
    /// <summary>Birthday</summary>
    Birthday = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Team_6
{
    /// <summary>Any</summary>
    Any = 0 /* auto */,
    /// <summary>Red</summary>
    Red = 0 /* red */,
    /// <summary>Blue</summary>
    Blue = 0 /* blue */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TFClass_7
{
    /// <summary>Any</summary>
    Any = 0 /* auto */,
    /// <summary>Scout</summary>
    Scout = 0 /* scout */,
    /// <summary>Sniper</summary>
    Sniper = 0 /* sniper */,
    /// <summary>Soldier</summary>
    Soldier = 0 /* soldier */,
    /// <summary>Demoman</summary>
    Demoman = 0 /* demoman */,
    /// <summary>Medic</summary>
    Medic = 0 /* medic */,
    /// <summary>Heavy</summary>
    Heavy = 0 /* heavyweapons */,
    /// <summary>Pyro</summary>
    Pyro = 0 /* pyro */,
    /// <summary>Spy</summary>
    Spy = 0 /* spy */,
    /// <summary>Engineer</summary>
    Engineer = 0 /* engineer */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum InitialCommand
{
    /// <summary>Go to specified Action Point</summary>
    GoToSpecifiedActionPoint = 0 /* goto action point */,
    /// <summary>Taunt</summary>
    Taunt = 0 /* taunt */,
    /// <summary>Leave the game</summary>
    LeaveTheGame = 0 /* despawn */,
    /// <summary>If Spy, Cloak</summary>
    IfSpyCloak = 0 /* cloak */,
    /// <summary>If Spy, Uncloak</summary>
    IfSpyUncloak = 0 /* uncloak */,
    /// <summary>Attack sentry gun at next action point</summary>
    AttackSentryGunAtNextActionPoint = 0 /* attack sentry at next action point */,
    /// <summary>If Spy, Disguise</summary>
    IfSpyDisguise = 0 /* disguise */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ActionOnDeath
{
    /// <summary>Repawn as usual</summary>
    RepawnAsUsual = 0,
    /// <summary>Remove self</summary>
    RemoveSelf = 1,
    /// <summary>Move to Spectator team</summary>
    MoveToSpectatorTeam = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum BotDifficulty
{
    /// <summary>Default</summary>
    Default = -1,
    /// <summary>Easy</summary>
    Easy = 0,
    /// <summary>Normal</summary>
    Normal = 1,
    /// <summary>Hard</summary>
    Hard = 2,
    /// <summary>Expert</summary>
    Expert = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Command
{
    /// <summary>Taunt</summary>
    Taunt = 0 /* taunt */,
    /// <summary>Leave the game</summary>
    LeaveTheGame = 0 /* despawn */,
    /// <summary>If Spy, Cloak</summary>
    IfSpyCloak = 0 /* cloak */,
    /// <summary>If Spy, Uncloak</summary>
    IfSpyUncloak = 0 /* uncloak */,
    /// <summary>Attack sentry gun at next action point</summary>
    AttackSentryGunAtNextActionPoint = 0 /* attack sentry at next action point */,
    /// <summary>If Spy, Disguise</summary>
    IfSpyDisguise = 0 /* disguise */,
    /// <summary>If Engineer, build a sentry gun at the nearest sentry hint</summary>
    IfEngineerBuildASentryGunAtTheNearestSentryHint = 0 /* build sentry at nearest sentry hint */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TeamToBlock
{
    /// <summary>Everyone</summary>
    Everyone = -1,
    /// <summary>Red</summary>
    Red = 2,
    /// <summary>Blue</summary>
    Blue = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Task
{
    /// <summary>Destroy Entity (Value = max range to attack from. -1 for no range restriction)</summary>
    DestroyEntityValueMaxRangeToAttackFrom1ForNoRangeRestriction = 1,
    /// <summary>Move to Entity</summary>
    MoveToEntity = 2,
    /// <summary>Wait (Value = seconds to wait)</summary>
    WaitValueSecondsToWait = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Hint
{
    /// <summary>Sniper Spot (aim at hint origin)</summary>
    SniperSpotAimAtHintOrigin = 0,
    /// <summary>Sentry Gun Spot (aim at hint origin)</summary>
    SentryGunSpotAimAtHintOrigin = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum StunType
{
    /// <summary>Movement</summary>
    Movement = 0,
    /// <summary>Controls + Movement</summary>
    ControlsMovement = 1,
    /// <summary>Loser State + Controls + Movement</summary>
    LoserStateControlsMovement = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Friendlyfire
{
    /// <summary>Damage attacker and enemies</summary>
    DamageAttackerAndEnemies = 0,
    /// <summary>Damage everyone</summary>
    DamageEveryone = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum WeaponType
{
    /// <summary>Rockets</summary>
    Rockets = 0,
    /// <summary>Grenades</summary>
    Grenades = 1,
    /// <summary>Arrows</summary>
    Arrows = 2,
    /// <summary>Stickies</summary>
    Stickies = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Add
{
    /// <summary>RemoveTag</summary>
    RemoveTag = 0,
    /// <summary>AddTag</summary>
    AddTag = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum InfiniteZombies
{
    /// <summary>NO</summary>
    NO = 0,
    /// <summary>Yes</summary>
    Yes = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ZombieType
{
    /// <summary>NORMAL</summary>
    NORMAL = 0,
    /// <summary>SKELETON KING</summary>
    SKELETONKING = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ZapperType
{
    /// <summary>Zap on touch</summary>
    ZapOnTouch = 0,
    /// <summary>Zap only on input</summary>
    ZapOnlyOnInput = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ScoreType
{
    /// <summary>Points</summary>
    Points = 0,
    /// <summary>Players alive</summary>
    PlayersAlive = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum MinigameType
{
    /// <summary>Halloween Collection</summary>
    HalloweenCollection = 1,
    /// <summary>Halloween Platforms</summary>
    HalloweenPlatforms = 2,
    /// <summary>Halloween Soccer</summary>
    HalloweenSoccer = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum ExactVelocityChoiceType
{
    /// <summary>Best</summary>
    Best = 0,
    /// <summary>Solution One</summary>
    SolutionOne = 1,
    /// <summary>Solution Two</summary>
    SolutionTwo = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Mode
{
    /// <summary>Always</summary>
    Always = 0,
    /// <summary>Only when model is occluded</summary>
    OnlyWhenModelIsOccluded = 1,
    /// <summary>Only when model is visible</summary>
    OnlyWhenModelIsVisible = 2,
}

