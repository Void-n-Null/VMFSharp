// Auto-generated from FGD file
namespace VMFSharp.Entities;

/// <summary>
/// FGD choices enum
/// </summary>
public enum CriterionVisibility
{
    /// <summary>Yes</summary>
    Yes = 0,
    /// <summary>No</summary>
    No = 1,
    /// <summary>Don't Care</summary>
    DonTCare = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum CriterionDistance
{
    /// <summary>Nearest</summary>
    Nearest = 0,
    /// <summary>Farthest</summary>
    Farthest = 1,
    /// <summary>Don't Care</summary>
    DonTCare = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum StartDisabled
{
    /// <summary>No</summary>
    No = 0,
    /// <summary>Yes</summary>
    Yes = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Newunit
{
    /// <summary>No, keep current</summary>
    NoKeepCurrent = 0,
    /// <summary>Yes, clear previous levels</summary>
    YesClearPreviousLevels = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Preset
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Huge Machine</summary>
    HugeMachine = 1,
    /// <summary>Big Machine</summary>
    BigMachine = 2,
    /// <summary>Machine</summary>
    Machine = 3,
    /// <summary>Slow Fade in</summary>
    SlowFadeIn = 4,
    /// <summary>Fade in</summary>
    FadeIn = 5,
    /// <summary>Quick Fade in</summary>
    QuickFadeIn = 6,
    /// <summary>Slow Pulse</summary>
    SlowPulse = 7,
    /// <summary>Pulse</summary>
    Pulse = 8,
    /// <summary>Quick pulse</summary>
    QuickPulse = 9,
    /// <summary>Slow Oscillator</summary>
    SlowOscillator = 10,
    /// <summary>Oscillator</summary>
    Oscillator = 11,
    /// <summary>Quick Oscillator</summary>
    QuickOscillator = 12,
    /// <summary>Grunge pitch</summary>
    GrungePitch = 13,
    /// <summary>Very low pitch</summary>
    VeryLowPitch = 14,
    /// <summary>Low pitch</summary>
    LowPitch = 15,
    /// <summary>High pitch</summary>
    HighPitch = 16,
    /// <summary>Very high pitch</summary>
    VeryHighPitch = 17,
    /// <summary>Screaming pitch</summary>
    ScreamingPitch = 18,
    /// <summary>Oscillate spinup/down</summary>
    OscillateSpinupDown = 19,
    /// <summary>Pulse spinup/down</summary>
    PulseSpinupDown = 20,
    /// <summary>Random pitch</summary>
    RandomPitch = 21,
    /// <summary>Random pitch fast</summary>
    RandomPitchFast = 22,
    /// <summary>Incremental Spinup</summary>
    IncrementalSpinup = 23,
    /// <summary>Alien</summary>
    Alien = 24,
    /// <summary>Bizzare</summary>
    Bizzare = 25,
    /// <summary>Planet X</summary>
    PlanetX = 26,
    /// <summary>Haunted</summary>
    Haunted = 27,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Solid
{
    /// <summary>Solid</summary>
    Solid = 0,
    /// <summary>Nonsolid</summary>
    Nonsolid = 1,
}

// RobotType - see Enums.cs (TF2 version)

/// <summary>
/// FGD choices enum
/// </summary>
public enum InitialState
{
    /// <summary>Off</summary>
    Off = 0,
    /// <summary>On</summary>
    On = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Gamematerial
{
    /// <summary>None (player's in the air)</summary>
    NonePlayerSInTheAir = 0,
    /// <summary>Concrete</summary>
    Concrete = 67,
    /// <summary>Metal</summary>
    Metal = 77,
    /// <summary>Dirt</summary>
    Dirt = 68,
    /// <summary>Vent</summary>
    Vent = 86,
    /// <summary>Grate</summary>
    Grate = 71,
    /// <summary>Tile</summary>
    Tile = 84,
    /// <summary>Slosh</summary>
    Slosh = 83,
    /// <summary>Wood</summary>
    Wood = 87,
    /// <summary>Computer</summary>
    Computer = 80,
    /// <summary>Glass</summary>
    Glass = 89,
    /// <summary>Flesh</summary>
    Flesh = 70,
    /// <summary>Clip</summary>
    Clip = 73,
    /// <summary>Foliage</summary>
    Foliage = 79,
    /// <summary>Sand</summary>
    Sand = 78,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Rendermode
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Color</summary>
    Color = 1,
    /// <summary>Texture</summary>
    Texture = 2,
    /// <summary>Glow</summary>
    Glow = 3,
    /// <summary>Solid</summary>
    Solid = 4,
    /// <summary>Additive</summary>
    Additive = 5,
    /// <summary>Additive Fractional Frame</summary>
    AdditiveFractionalFrame = 7,
    /// <summary>World Space Glow</summary>
    WorldSpaceGlow = 9,
    /// <summary>Dont Render</summary>
    DontRender = 10,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Renderfx
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Slow Pulse</summary>
    SlowPulse = 1,
    /// <summary>Fast Pulse</summary>
    FastPulse = 2,
    /// <summary>Slow Wide Pulse</summary>
    SlowWidePulse = 3,
    /// <summary>Fast Wide Pulse</summary>
    FastWidePulse = 4,
    /// <summary>Slow Strobe</summary>
    SlowStrobe = 9,
    /// <summary>Fast Strobe</summary>
    FastStrobe = 10,
    /// <summary>Faster Strobe</summary>
    FasterStrobe = 11,
    /// <summary>Slow Flicker</summary>
    SlowFlicker = 12,
    /// <summary>Fast Flicker</summary>
    FastFlicker = 13,
    /// <summary>Slow Fade Away</summary>
    SlowFadeAway = 5,
    /// <summary>Fast Fade Away</summary>
    FastFadeAway = 6,
    /// <summary>Slow Become Solid</summary>
    SlowBecomeSolid = 7,
    /// <summary>Fast Become Solid</summary>
    FastBecomeSolid = 8,
    /// <summary>Constant Glow</summary>
    ConstantGlow = 14,
    /// <summary>Distort</summary>
    Distort = 15,
    /// <summary>Hologram (Distort + fade)</summary>
    HologramDistortFade = 16,
    /// <summary>Cull By Distance (TEST)</summary>
    CullByDistanceTEST = 23,
    /// <summary>Spotlight FX</summary>
    SpotlightFX = 24,
    /// <summary>Fade Near</summary>
    FadeNear = 26,
}

// Solidity - see Enums.cs (TF2 version)

/// <summary>
/// FGD choices enum
/// </summary>
public enum InputFilter
{
    /// <summary>Allow all inputs</summary>
    AllowAllInputs = 0,
    /// <summary>Ignore Touch/Untouch</summary>
    IgnoreTouchUntouch = 8,
    /// <summary>Ignore Use</summary>
    IgnoreUse = 16,
    /// <summary>Ignore All</summary>
    IgnoreAll = 32,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Cycletype
{
    /// <summary>Random</summary>
    Random = 0,
    /// <summary>Forward</summary>
    Forward = 1,
    /// <summary>Backward</summary>
    Backward = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Nolistrepeat
{
    /// <summary>Allow List Repeats</summary>
    AllowListRepeats = 0,
    /// <summary>No List Repeats</summary>
    NoListRepeats = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TouchType
{
    /// <summary>Not a tripwire</summary>
    NotATripwire = 0,
    /// <summary>Player Only</summary>
    PlayerOnly = 1,
    /// <summary>NPC Only</summary>
    NPCOnly = 2,
    /// <summary>Player or NPC</summary>
    PlayerOrNPC = 3,
    /// <summary>Player or NPC or Physprop</summary>
    PlayerOrNPCOrPhysprop = 4,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Beveragetype
{
    /// <summary>Coca-Cola</summary>
    CocaCola = 0,
    /// <summary>Sprite</summary>
    Sprite = 1,
    /// <summary>Diet Coke</summary>
    DietCoke = 2,
    /// <summary>Orange</summary>
    Orange = 3,
    /// <summary>Surge</summary>
    Surge = 4,
    /// <summary>Moxie</summary>
    Moxie = 5,
    /// <summary>Random</summary>
    Random = 6,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Particletype
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Smooth Fade</summary>
    SmoothFade = 1,
    /// <summary>Pulled</summary>
    Pulled = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Color
{
    /// <summary>Red (Human)</summary>
    RedHuman = 0,
    /// <summary>Yellow (Alien)</summary>
    YellowAlien = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Rendermode_1
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Solid</summary>
    Solid = 4,
    /// <summary>Additive</summary>
    Additive = 5,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Firetype
{
    /// <summary>Natural</summary>
    Natural = 0,
    /// <summary>Plasma</summary>
    Plasma = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Mindxlevel
{
    /// <summary>default (lowest)</summary>
    DefaultLowest = 0,
    /// <summary>dx7</summary>
    Dx7 = 70,
    /// <summary>dx8.0 (4600Ti)</summary>
    Dx804600Ti = 80,
    /// <summary>dx8.1 (FX5200)</summary>
    Dx81FX5200 = 81,
    /// <summary>dx9 SM2.0</summary>
    Dx9SM20 = 90,
    /// <summary>dx9 SM3.0</summary>
    Dx9SM30 = 95,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Maxdxlevel
{
    /// <summary>default (highest)</summary>
    DefaultHighest = 0,
    /// <summary>dx6</summary>
    Dx6 = 60,
    /// <summary>dx7</summary>
    Dx7 = 70,
    /// <summary>dx8.0 (4600Ti)</summary>
    Dx804600Ti = 80,
    /// <summary>dx8.1 (FX5200)</summary>
    Dx81FX5200 = 81,
    /// <summary>dx9 SM2.0</summary>
    Dx9SM20 = 90,
    /// <summary>dx9 SM3.0</summary>
    Dx9SM30 = 95,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum RobotType_2
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Heat Wave</summary>
    HeatWave = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Dissolvetype
{
    /// <summary>None</summary>
    None = -1,
    /// <summary>Energy</summary>
    Energy = 0,
    /// <summary>Heavy electrical</summary>
    HeavyElectrical = 1,
    /// <summary>Light electrical</summary>
    LightElectrical = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Messageattenuation
{
    /// <summary>Small Radius</summary>
    SmallRadius = 0,
    /// <summary>Medium Radius</summary>
    MediumRadius = 1,
    /// <summary>Large  Radius</summary>
    LargeRadius = 2,
    /// <summary>Play Everywhere</summary>
    PlayEverywhere = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Shootsounds
{
    /// <summary>None</summary>
    None = -1,
    /// <summary>Glass</summary>
    Glass = 0,
    /// <summary>Wood</summary>
    Wood = 1,
    /// <summary>Metal</summary>
    Metal = 2,
    /// <summary>Flesh</summary>
    Flesh = 3,
    /// <summary>Concrete</summary>
    Concrete = 4,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Simulation
{
    /// <summary>Point</summary>
    Point = 0,
    /// <summary>Physics</summary>
    Physics = 1,
    /// <summary>Ragdoll</summary>
    Ragdoll = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Soundscape
{
    /// <summary>Nothing</summary>
    Nothing = 0 /* Nothing */,
    /// <summary>Automatic</summary>
    Automatic = 0 /* Automatic */,
    /// <summary>Automatic (dialog)</summary>
    AutomaticDialog = 0 /* Automatic_Dialog */,
    /// <summary>Indoor</summary>
    Indoor = 0 /* GenericIndoor */,
    /// <summary>Outdoor</summary>
    Outdoor = 0 /* GenericOutdoor */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Magnitude
{
    /// <summary>Small</summary>
    Small = 1,
    /// <summary>Medium</summary>
    Medium = 2,
    /// <summary>Large</summary>
    Large = 5,
    /// <summary>Huge</summary>
    Huge = 8,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum TrailLength
{
    /// <summary>Short</summary>
    Short = 1,
    /// <summary>Medium</summary>
    Medium = 2,
    /// <summary>Long</summary>
    Long = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Effect
{
    /// <summary>Fade In/Out</summary>
    FadeInOut = 0,
    /// <summary>Credits</summary>
    Credits = 1,
    /// <summary>Scan Out</summary>
    ScanOut = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Channel
{
    /// <summary>Channel 1</summary>
    Channel1 = 1,
    /// <summary>Channel 2</summary>
    Channel2 = 2,
    /// <summary>Channel 3</summary>
    Channel3 = 3,
    /// <summary>Channel 4</summary>
    Channel4 = 4,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Hinttype
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>World: Window</summary>
    WorldWindow = 2,
    /// <summary>World: Act Busy Hint</summary>
    WorldActBusyHint = 12,
    /// <summary>World: Visually Interesting</summary>
    WorldVisuallyInteresting = 13,
    /// <summary>World: Visually Interesting (Don't aim at)</summary>
    WorldVisuallyInterestingDonTAimAt = 14,
    /// <summary>World: Inhibit Combine Mines within 15 feet</summary>
    WorldInhibitCombineMinesWithin15Feet = 15,
    /// <summary>World: Visually Interesting (Stealth mode)</summary>
    WorldVisuallyInterestingStealthMode = 16,
    /// <summary>Crouch Cover Medium</summary>
    CrouchCoverMedium = 100,
    /// <summary>Crouch Cover Low</summary>
    CrouchCoverLow = 101,
    /// <summary>Waste Scanner Spawn</summary>
    WasteScannerSpawn = 102,
    /// <summary>Entrance / Exit Pinch</summary>
    EntranceExitPinch = 103,
    /// <summary>Enemy Disadvantage Point</summary>
    EnemyDisadvantagePoint = 105,
    /// <summary>Health Kit</summary>
    HealthKit = 106,
    /// <summary>Antlion: Burrow Point</summary>
    AntlionBurrowPoint = 400,
    /// <summary>Antlion: Thumper Flee Point</summary>
    AntlionThumperFleePoint = 401,
    /// <summary>Headcrab: Burrow Point</summary>
    HeadcrabBurrowPoint = 450,
    /// <summary>Headcrab: Exit Pod Point</summary>
    HeadcrabExitPodPoint = 451,
    /// <summary>Roller: Patrol Point</summary>
    RollerPatrolPoint = 500,
    /// <summary>Roller: Cleanup Spot</summary>
    RollerCleanupSpot = 501,
    /// <summary>Crow: Fly to point</summary>
    CrowFlyToPoint = 700,
    /// <summary>Crow: Perch point</summary>
    CrowPerchPoint = 701,
    /// <summary>Follower: Wait point</summary>
    FollowerWaitPoint = 900,
    /// <summary>Override jump permission</summary>
    OverrideJumpPermission = 901,
    /// <summary>Player squad transition point</summary>
    PlayerSquadTransitionPoint = 902,
    /// <summary>NPC exit point</summary>
    NPCExitPoint = 903,
    /// <summary>Strider node</summary>
    StriderNode = 904,
    /// <summary>Player Ally: Push away destination</summary>
    PlayerAllyPushAwayDestination = 950,
    /// <summary>PLayer Ally: Fear withdrawal destination</summary>
    PLayerAllyFearWithdrawalDestination = 951,
    /// <summary>HL1 World: Machinery</summary>
    HL1WorldMachinery = 1000,
    /// <summary>HL1 World: Blinking Light</summary>
    HL1WorldBlinkingLight = 1001,
    /// <summary>HL1 World: Human Blood</summary>
    HL1WorldHumanBlood = 1002,
    /// <summary>HL1 World: Alien Blood</summary>
    HL1WorldAlienBlood = 1003,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum NodeFOV
{
    /// <summary>45 Degrees</summary>
    _45Degrees = 45,
    /// <summary>90 Degrees</summary>
    _90Degrees = 90,
    /// <summary>180 Degrees</summary>
    _180Degrees = 180,
    /// <summary>360 Degrees</summary>
    _360Degrees = 360,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum IgnoreFacing
{
    /// <summary>No</summary>
    No = 0,
    /// <summary>Yes</summary>
    Yes = 1,
    /// <summary>Default</summary>
    Default = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum MinimumState
{
    /// <summary>Idle</summary>
    Idle = 1,
    /// <summary>Alert</summary>
    Alert = 2,
    /// <summary>Combat</summary>
    Combat = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Linktype
{
    /// <summary>Ground</summary>
    Ground = 1,
    /// <summary>Jump</summary>
    Jump = 2,
    /// <summary>Fly</summary>
    Fly = 4,
    /// <summary>Climb</summary>
    Climb = 8,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Style
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Fluorescent flicker</summary>
    FluorescentFlicker = 10,
    /// <summary>Slow, strong pulse</summary>
    SlowStrongPulse = 2,
    /// <summary>Slow pulse, noblack</summary>
    SlowPulseNoblack = 11,
    /// <summary>Gentle pulse</summary>
    GentlePulse = 5,
    /// <summary>Flicker A</summary>
    FlickerA = 1,
    /// <summary>Flicker B</summary>
    FlickerB = 6,
    /// <summary>Candle A</summary>
    CandleA = 3,
    /// <summary>Candle B</summary>
    CandleB = 7,
    /// <summary>Candle C</summary>
    CandleC = 8,
    /// <summary>Fast strobe</summary>
    FastStrobe = 4,
    /// <summary>Slow strobe</summary>
    SlowStrobe = 9,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Solidbsp
{
    /// <summary>VPhysics</summary>
    VPhysics = 0,
    /// <summary>BSP</summary>
    BSP = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PositionInterpolator
{
    /// <summary>Linear</summary>
    Linear = 0,
    /// <summary>Catmull-Rom Spline</summary>
    CatmullRomSpline = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum NoRotate
{
    /// <summary>Yes</summary>
    Yes = 0,
    /// <summary>No</summary>
    No = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum RobotType_3
{
    /// <summary>Rope</summary>
    Rope = 0,
    /// <summary>Semi-rigid</summary>
    SemiRigid = 1,
    /// <summary>Rigid</summary>
    Rigid = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PositionInterpolator_4
{
    /// <summary>Linear</summary>
    Linear = 0,
    /// <summary>Catmull-Rom Spline</summary>
    CatmullRomSpline = 1,
    /// <summary>Rope</summary>
    Rope = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Sounds
{
    /// <summary>None (Silent)</summary>
    NoneSilent = 0,
    /// <summary>Big zap &amp; Warmup</summary>
    BigZapWarmup = 1,
    /// <summary>Access Denied</summary>
    AccessDenied = 2,
    /// <summary>Access Granted</summary>
    AccessGranted = 3,
    /// <summary>Quick Combolock</summary>
    QuickCombolock = 4,
    /// <summary>Power Deadbolt 1</summary>
    PowerDeadbolt1 = 5,
    /// <summary>Power Deadbolt 2</summary>
    PowerDeadbolt2 = 6,
    /// <summary>Plunger</summary>
    Plunger = 7,
    /// <summary>Small zap</summary>
    SmallZap = 8,
    /// <summary>Keycard Sound</summary>
    KeycardSound = 9,
    /// <summary>Buzz</summary>
    Buzz = 10,
    /// <summary>Buzz Off</summary>
    BuzzOff = 11,
    /// <summary>latch locked</summary>
    LatchLocked = 12,
    /// <summary>Latch Unlocked</summary>
    LatchUnlocked = 13,
    /// <summary>Lightswitch</summary>
    Lightswitch = 14,
    /// <summary>small bleek</summary>
    SmallBleek = 15,
    /// <summary>small deny</summary>
    SmallDeny = 16,
    /// <summary>small doop</summary>
    SmallDoop = 17,
    /// <summary>small tech deny</summary>
    SmallTechDeny = 18,
    /// <summary>click and combine screen fuzz</summary>
    ClickAndCombineScreenFuzz = 19,
    /// <summary>roomy beep</summary>
    RoomyBeep = 20,
    /// <summary>lever or wheel: turn + move sqeek</summary>
    LeverOrWheelTurnMoveSqeek = 21,
    /// <summary>lever or wheel: latch + release gas</summary>
    LeverOrWheelLatchReleaseGas = 22,
    /// <summary>lever or wheel: ratchet + sqeek</summary>
    LeverOrWheelRatchetSqeek = 23,
    /// <summary>lever or wheel: large ratchet</summary>
    LeverOrWheelLargeRatchet = 24,
    /// <summary>lever or wheel: clanky + gas release</summary>
    LeverOrWheelClankyGasRelease = 25,
    /// <summary>lever or wheel: latch + large metal thud</summary>
    LeverOrWheelLatchLargeMetalThud = 26,
    /// <summary>lever or wheel: smaller ratchet</summary>
    LeverOrWheelSmallerRatchet = 27,
    /// <summary>lever or wheel: smaller lever move</summary>
    LeverOrWheelSmallerLeverMove = 28,
    /// <summary>shock buzz</summary>
    ShockBuzz = 31,
    /// <summary>clickbeep</summary>
    Clickbeep = 32,
    /// <summary>tech blip</summary>
    TechBlip = 33,
    /// <summary>clickbeepbeep open</summary>
    ClickbeepbeepOpen = 34,
    /// <summary>small high blip</summary>
    SmallHighBlip = 35,
    /// <summary>small tech fuzz blip</summary>
    SmallTechFuzzBlip = 36,
    /// <summary>small click bleep (change to lightswitch)</summary>
    SmallClickBleepChangeToLightswitch = 37,
    /// <summary>combine door lock - locked</summary>
    CombineDoorLockLocked = 40,
    /// <summary>combine blip growl</summary>
    CombineBlipGrowl = 41,
    /// <summary>combine squick growl</summary>
    CombineSquickGrowl = 42,
    /// <summary>combine whine purr</summary>
    CombineWhinePurr = 43,
    /// <summary>combine click talk</summary>
    CombineClickTalk = 44,
    /// <summary>combine click growl fizz</summary>
    CombineClickGrowlFizz = 45,
    /// <summary>combine click fizz (deny)</summary>
    CombineClickFizzDeny = 46,
    /// <summary>combine click talker</summary>
    CombineClickTalker = 47,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum LockedSound
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Access Denied</summary>
    AccessDenied = 2,
    /// <summary>Small zap</summary>
    SmallZap = 8,
    /// <summary>Buzz</summary>
    Buzz = 10,
    /// <summary>Buzz Off</summary>
    BuzzOff = 11,
    /// <summary>Latch Locked</summary>
    LatchLocked = 12,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum UnlockedSound
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Big zap &amp; Warmup</summary>
    BigZapWarmup = 1,
    /// <summary>Access Granted</summary>
    AccessGranted = 3,
    /// <summary>Quick Combolock</summary>
    QuickCombolock = 4,
    /// <summary>Power Deadbolt 1</summary>
    PowerDeadbolt1 = 5,
    /// <summary>Power Deadbolt 2</summary>
    PowerDeadbolt2 = 6,
    /// <summary>Plunger</summary>
    Plunger = 7,
    /// <summary>Small zap</summary>
    SmallZap = 8,
    /// <summary>Keycard Sound</summary>
    KeycardSound = 9,
    /// <summary>Buzz</summary>
    Buzz = 10,
    /// <summary>Latch Unlocked</summary>
    LatchUnlocked = 13,
    /// <summary>Lightswitch</summary>
    Lightswitch = 14,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum LockedSentence
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Gen. Access Denied</summary>
    GenAccessDenied = 1,
    /// <summary>Security Lockout</summary>
    SecurityLockout = 2,
    /// <summary>Blast Door</summary>
    BlastDoor = 3,
    /// <summary>Fire Door</summary>
    FireDoor = 4,
    /// <summary>Chemical Door</summary>
    ChemicalDoor = 5,
    /// <summary>Radiation Door</summary>
    RadiationDoor = 6,
    /// <summary>Gen. Containment</summary>
    GenContainment = 7,
    /// <summary>Maintenance Door</summary>
    MaintenanceDoor = 8,
    /// <summary>Broken Shut Door</summary>
    BrokenShutDoor = 9,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum UnlockedSentence
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Gen. Access Granted</summary>
    GenAccessGranted = 1,
    /// <summary>Security Disengaged</summary>
    SecurityDisengaged = 2,
    /// <summary>Blast Door</summary>
    BlastDoor = 3,
    /// <summary>Fire Door</summary>
    FireDoor = 4,
    /// <summary>Chemical Door</summary>
    ChemicalDoor = 5,
    /// <summary>Radiation Door</summary>
    RadiationDoor = 6,
    /// <summary>Gen. Containment</summary>
    GenContainment = 7,
    /// <summary>Maintenance area</summary>
    MaintenanceArea = 8,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Sounds_5
{
    /// <summary>None (Silent)</summary>
    NoneSilent = 0,
    /// <summary>Squeaky</summary>
    Squeaky = 21,
    /// <summary>Squeaky Pneumatic</summary>
    SqueakyPneumatic = 22,
    /// <summary>Ratchet Groan</summary>
    RatchetGroan = 23,
    /// <summary>Clean Ratchet</summary>
    CleanRatchet = 24,
    /// <summary>Gas Clunk</summary>
    GasClunk = 25,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Sounds_6
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Big zap &amp; Warmup</summary>
    BigZapWarmup = 1,
    /// <summary>Access Denied</summary>
    AccessDenied = 2,
    /// <summary>Access Granted</summary>
    AccessGranted = 3,
    /// <summary>Quick Combolock</summary>
    QuickCombolock = 4,
    /// <summary>Power Deadbolt 1</summary>
    PowerDeadbolt1 = 5,
    /// <summary>Power Deadbolt 2</summary>
    PowerDeadbolt2 = 6,
    /// <summary>Plunger</summary>
    Plunger = 7,
    /// <summary>Small zap</summary>
    SmallZap = 8,
    /// <summary>Keycard Sound</summary>
    KeycardSound = 9,
    /// <summary>Squeaky</summary>
    Squeaky = 21,
    /// <summary>Squeaky Pneumatic</summary>
    SqueakyPneumatic = 22,
    /// <summary>Ratchet Groan</summary>
    RatchetGroan = 23,
    /// <summary>Clean Ratchet</summary>
    CleanRatchet = 24,
    /// <summary>Gas Clunk</summary>
    GasClunk = 25,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Startdirection
{
    /// <summary>Forward</summary>
    Forward = -1,
    /// <summary>Backward</summary>
    Backward = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Spawnpos
{
    /// <summary>Closed</summary>
    Closed = 0,
    /// <summary>Open</summary>
    Open = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Hardware
{
    /// <summary>&lt;None&gt;</summary>
    None = 0,
    /// <summary>Lever</summary>
    Lever = 1,
    /// <summary>Push bar</summary>
    PushBar = 2,
    /// <summary>Keypad</summary>
    Keypad = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Spawnpos_7
{
    /// <summary>Closed</summary>
    Closed = 0,
    /// <summary>Open forward</summary>
    OpenForward = 1,
    /// <summary>Open back</summary>
    OpenBack = 2,
    /// <summary>Ajar (use Ajar Angles)</summary>
    AjarUseAjarAngles = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Opendir
{
    /// <summary>Open Both Directions</summary>
    OpenBothDirections = 0,
    /// <summary>Open Forward Only</summary>
    OpenForwardOnly = 1,
    /// <summary>Open Backward Only</summary>
    OpenBackwardOnly = 2,
}

// Team - see Enums.cs (TF2 version)

/// <summary>
/// FGD choices enum
/// </summary>
public enum Cubemapsize
{
    /// <summary>Default</summary>
    Default = 0,
    /// <summary>1x1</summary>
    _1x1 = 1,
    /// <summary>2x2</summary>
    _2x2 = 2,
    /// <summary>4x4</summary>
    _4x4 = 3,
    /// <summary>8x8</summary>
    _8x8 = 4,
    /// <summary>16x16</summary>
    _16x16 = 5,
    /// <summary>32x32</summary>
    _32x32 = 6,
    /// <summary>64x64</summary>
    _64x64 = 7,
    /// <summary>128x128</summary>
    _128x128 = 8,
    /// <summary>256x256</summary>
    _256x256 = 9,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Globalstate
{
    /// <summary>Gordon pre-criminal</summary>
    GordonPreCriminal = 0 /* gordon_precriminal */,
    /// <summary>Antlions are player allies</summary>
    AntlionsArePlayerAllies = 0 /* antlion_allied */,
    /// <summary>Suit sprint function not yet enabled</summary>
    SuitSprintFunctionNotYetEnabled = 0 /* suit_no_sprint */,
    /// <summary>Super phys gun is enabled</summary>
    SuperPhysGunIsEnabled = 0 /* super_phys_gun */,
    /// <summary>Friendly encounter sequence (lower weapons, etc.)</summary>
    FriendlyEncounterSequenceLowerWeaponsEtc = 0 /* friendly_encounter */,
    /// <summary>Gordon is invulnerable</summary>
    GordonIsInvulnerable = 0 /* gordon_invulnerable */,
    /// <summary>Don't spawn seagulls on the jeep</summary>
    DonTSpawnSeagullsOnTheJeep = 0 /* no_seagulls_on_jeep */,
    /// <summary>Game is running on a console</summary>
    GameIsRunningOnAConsole = 0 /* is_console */,
    /// <summary>Game is running on a PC</summary>
    GameIsRunningOnAPC = 0 /* is_pc */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum FModulationType
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Sine</summary>
    Sine = 1,
    /// <summary>Square</summary>
    Square = 2,
    /// <summary>Triangle</summary>
    Triangle = 3,
    /// <summary>Sawtooth</summary>
    Sawtooth = 4,
    /// <summary>Noise</summary>
    Noise = 5,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum SpeakerDspPreset
{
    /// <summary>Use Default</summary>
    UseDefault = 0,
    /// <summary>1 NO EFFECT</summary>
    _1NOEFFECT = 50,
    /// <summary>2 (DUPLICATE OF 1)</summary>
    _2DUPLICATEOF1 = 51,
    /// <summary>3 (DUPLICATE OF 1)</summary>
    _3DUPLICATEOF1 = 52,
    /// <summary>4 (DUPLICATE OF 1)</summary>
    _4DUPLICATEOF1 = 53,
    /// <summary>5 (DUPLICATE OF 1)</summary>
    _5DUPLICATEOF1 = 54,
    /// <summary>6 SPEAKER, LOUDER</summary>
    _6SPEAKERLOUDER = 55,
    /// <summary>7 SPEAKER VERY SMALL</summary>
    _7SPEAKERVERYSMALL = 56,
    /// <summary>8 LOUDSPEAKER, ECHO</summary>
    _8LOUDSPEAKERECHO = 57,
    /// <summary>9 SPEAKER SMALL</summary>
    _9SPEAKERSMALL = 58,
    /// <summary>10 SPEAKER TINY</summary>
    _10SPEAKERTINY = 59,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Navprop
{
    /// <summary>NPCs Ignore this when navigating (they'll bump into it)</summary>
    NPCsIgnoreThisWhenNavigatingTheyLlBumpIntoIt = 0 /* Ignore */,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Filtertype
{
    /// <summary>AND (all filters must pass)</summary>
    ANDAllFiltersMustPass = 0,
    /// <summary>OR (any filter must pass)</summary>
    ORAnyFilterMustPass = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum DamageType
{
    /// <summary>GENERIC</summary>
    GENERIC = 0,
    /// <summary>CRUSH</summary>
    CRUSH = 1,
    /// <summary>BULLET</summary>
    BULLET = 2,
    /// <summary>SLASH</summary>
    SLASH = 4,
    /// <summary>BURN</summary>
    BURN = 8,
    /// <summary>FREEZE</summary>
    FREEZE = 16,
    /// <summary>FALL</summary>
    FALL = 32,
    /// <summary>BLAST</summary>
    BLAST = 64,
    /// <summary>CLUB</summary>
    CLUB = 128,
    /// <summary>SHOCK</summary>
    SHOCK = 256,
    /// <summary>SONIC</summary>
    SONIC = 512,
    /// <summary>ENERGYBEAM</summary>
    ENERGYBEAM = 1024,
    /// <summary>DROWN</summary>
    DROWN = 16384,
    /// <summary>PARALYSE</summary>
    PARALYSE = 32768,
    /// <summary>NERVEGAS</summary>
    NERVEGAS = 65536,
    /// <summary>POISON</summary>
    POISON = 131072,
    /// <summary>RADIATION</summary>
    RADIATION = 262144,
    /// <summary>DROWNRECOVER</summary>
    DROWNRECOVER = 524288,
    /// <summary>CHEMICAL</summary>
    CHEMICAL = 1048576,
    /// <summary>SLOWBURN</summary>
    SLOWBURN = 2097152,
    /// <summary>SLOWFREEZE</summary>
    SLOWFREEZE = 4194304,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Damagetype
{
    /// <summary>Blunt</summary>
    Blunt = 0,
    /// <summary>Sharp</summary>
    Sharp = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Notsolid
{
    /// <summary>Solid to World</summary>
    SolidToWorld = 0,
    /// <summary>Passes through World</summary>
    PassesThroughWorld = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Propdata
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Wooden.Tiny</summary>
    WoodenTiny = 1,
    /// <summary>Wooden.Small</summary>
    WoodenSmall = 2,
    /// <summary>Wooden.Medium</summary>
    WoodenMedium = 3,
    /// <summary>Wooden.Large</summary>
    WoodenLarge = 4,
    /// <summary>Wooden.Huge</summary>
    WoodenHuge = 5,
    /// <summary>Metal.Small</summary>
    MetalSmall = 6,
    /// <summary>Metal.Medium</summary>
    MetalMedium = 7,
    /// <summary>Metal.Large</summary>
    MetalLarge = 8,
    /// <summary>Cardboard.Small</summary>
    CardboardSmall = 9,
    /// <summary>Cardboard.Medium</summary>
    CardboardMedium = 10,
    /// <summary>Cardboard.Large</summary>
    CardboardLarge = 11,
    /// <summary>Stone.Small</summary>
    StoneSmall = 12,
    /// <summary>Stone.Medium</summary>
    StoneMedium = 13,
    /// <summary>Stone.Large</summary>
    StoneLarge = 14,
    /// <summary>Stone.Huge</summary>
    StoneHuge = 15,
    /// <summary>Glass.Small</summary>
    GlassSmall = 16,
    /// <summary>Plastic.Small</summary>
    PlasticSmall = 17,
    /// <summary>Plastic.Medium</summary>
    PlasticMedium = 18,
    /// <summary>Plastic.Large</summary>
    PlasticLarge = 19,
    /// <summary>Pottery.Small</summary>
    PotterySmall = 20,
    /// <summary>Pottery.Medium</summary>
    PotteryMedium = 21,
    /// <summary>Pottery.Large</summary>
    PotteryLarge = 22,
    /// <summary>Pottery.Huge</summary>
    PotteryHuge = 23,
    /// <summary>Glass.Window</summary>
    GlassWindow = 24,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Material
{
    /// <summary>Glass</summary>
    Glass = 0,
    /// <summary>Wood</summary>
    Wood = 1,
    /// <summary>Metal</summary>
    Metal = 2,
    /// <summary>Flesh</summary>
    Flesh = 3,
    /// <summary>CinderBlock</summary>
    CinderBlock = 4,
    /// <summary>Ceiling Tile</summary>
    CeilingTile = 5,
    /// <summary>Computer</summary>
    Computer = 6,
    /// <summary>Unbreakable Glass</summary>
    UnbreakableGlass = 7,
    /// <summary>Rocks</summary>
    Rocks = 8,
    /// <summary>None</summary>
    None = 10,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Explosion
{
    /// <summary>Random</summary>
    Random = 0,
    /// <summary>Relative to Attack</summary>
    RelativeToAttack = 1,
    /// <summary>Use Precise Gib Dir</summary>
    UsePreciseGibDir = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Spawnobject
{
    /// <summary>item_battery</summary>
    Item_Battery = 1,
    /// <summary>item_healthkit</summary>
    Item_Healthkit = 2,
    /// <summary>item_ammo_pistol</summary>
    Item_Ammo_Pistol = 3,
    /// <summary>item_ammo_pistol_large</summary>
    Item_Ammo_Pistol_Large = 4,
    /// <summary>item_ammo_smg1</summary>
    Item_Ammo_Smg1 = 5,
    /// <summary>item_ammo_smg1_large</summary>
    Item_Ammo_Smg1_Large = 6,
    /// <summary>item_ammo_ar2</summary>
    Item_Ammo_Ar2 = 7,
    /// <summary>item_ammo_ar2_large</summary>
    Item_Ammo_Ar2_Large = 8,
    /// <summary>item_box_buckshot</summary>
    Item_Box_Buckshot = 9,
    /// <summary>item_flare_round</summary>
    Item_Flare_Round = 10,
    /// <summary>item_box_flare_rounds</summary>
    Item_Box_Flare_Rounds = 11,
    /// <summary>item_ml_grenade</summary>
    Item_Ml_Grenade = 12,
    /// <summary>item_smg1_grenade</summary>
    Item_Smg1_Grenade = 13,
    /// <summary>item_box_sniper_rounds</summary>
    Item_Box_Sniper_Rounds = 14,
    /// <summary>unused1</summary>
    Unused1 = 15,
    /// <summary>weapon_stunstick</summary>
    Weapon_Stunstick = 16,
    /// <summary>weapon_ar1</summary>
    Weapon_Ar1 = 17,
    /// <summary>weapon_ar2</summary>
    Weapon_Ar2 = 18,
    /// <summary>unused2</summary>
    Unused2 = 19,
    /// <summary>weapon_ml</summary>
    Weapon_Ml = 20,
    /// <summary>weapon_smg1</summary>
    Weapon_Smg1 = 21,
    /// <summary>weapon_smg2</summary>
    Weapon_Smg2 = 22,
    /// <summary>weapon_slam</summary>
    Weapon_Slam = 23,
    /// <summary>weapon_shotgun</summary>
    Weapon_Shotgun = 24,
    /// <summary>weapon_molotov</summary>
    Weapon_Molotov = 25,
    /// <summary>item_dynamic_resupply</summary>
    Item_Dynamic_Resupply = 26,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum PerformanceMode
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>No Gibs</summary>
    NoGibs = 1,
    /// <summary>Full Gibs on All Platforms</summary>
    FullGibsOnAllPlatforms = 2,
    /// <summary>Reduced gibs</summary>
    ReducedGibs = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Solid_8
{
    /// <summary>Not Solid</summary>
    NotSolid = 0,
    /// <summary>Use Bounding Box</summary>
    UseBoundingBox = 2,
    /// <summary>Use VPhysics</summary>
    UseVPhysics = 6,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Physicsmode
{
    /// <summary>Auto Detect</summary>
    AutoDetect = 0,
    /// <summary>Solid, Server-side</summary>
    SolidServerSide = 1,
    /// <summary>Non-Solid, Server-side</summary>
    NonSolidServerSide = 2,
    /// <summary>Non-Solid, Client-side</summary>
    NonSolidClientSide = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Solid_9
{
    /// <summary>Not Solid</summary>
    NotSolid = 0,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum StartActive
{
    /// <summary>Inactive</summary>
    Inactive = 0,
    /// <summary>Active</summary>
    Active = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Surfacetype
{
    /// <summary>Glass</summary>
    Glass = 0,
    /// <summary>Tile</summary>
    Tile = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Preciptype
{
    /// <summary>Rain</summary>
    Rain = 0,
    /// <summary>Snow</summary>
    Snow = 1,
    /// <summary>Ash</summary>
    Ash = 2,
    /// <summary>Snowfall</summary>
    Snowfall = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Movesnd
{
    /// <summary>No Sound</summary>
    NoSound = 0,
    /// <summary>big elev 1</summary>
    BigElev1 = 1,
    /// <summary>big elev 2</summary>
    BigElev2 = 2,
    /// <summary>tech elev 1</summary>
    TechElev1 = 3,
    /// <summary>tech elev 2</summary>
    TechElev2 = 4,
    /// <summary>tech elev 3</summary>
    TechElev3 = 5,
    /// <summary>freight elev 1</summary>
    FreightElev1 = 6,
    /// <summary>freight elev 2</summary>
    FreightElev2 = 7,
    /// <summary>heavy elev</summary>
    HeavyElev = 8,
    /// <summary>rack elev</summary>
    RackElev = 9,
    /// <summary>rail elev</summary>
    RailElev = 10,
    /// <summary>squeek elev</summary>
    SqueekElev = 11,
    /// <summary>odd elev 1</summary>
    OddElev1 = 12,
    /// <summary>odd elev 2</summary>
    OddElev2 = 13,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Stopsnd
{
    /// <summary>No Sound</summary>
    NoSound = 0,
    /// <summary>big elev stop1</summary>
    BigElevStop1 = 1,
    /// <summary>big elev stop2</summary>
    BigElevStop2 = 2,
    /// <summary>freight elev stop</summary>
    FreightElevStop = 3,
    /// <summary>heavy elev stop</summary>
    HeavyElevStop = 4,
    /// <summary>rack stop</summary>
    RackStop = 5,
    /// <summary>rail stop</summary>
    RailStop = 6,
    /// <summary>squeek stop</summary>
    SqueekStop = 7,
    /// <summary>quick stop</summary>
    QuickStop = 8,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Velocitytype
{
    /// <summary>Instantaneously</summary>
    Instantaneously = 0,
    /// <summary>Linear blend</summary>
    LinearBlend = 1,
    /// <summary>Ease in/ease out</summary>
    EaseInEaseOut = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Orientationtype
{
    /// <summary>Never (fixed orientation)</summary>
    NeverFixedOrientation = 0,
    /// <summary>Near path_tracks</summary>
    NearPath_Tracks = 1,
    /// <summary>Linear blend</summary>
    LinearBlend = 2,
    /// <summary>Ease in/ease out</summary>
    EaseInEaseOut = 3,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Orientationtype_10
{
    /// <summary>No change</summary>
    NoChange = 0,
    /// <summary>Face direction of motion</summary>
    FaceDirectionOfMotion = 1,
    /// <summary>Face this path_track's angles</summary>
    FaceThisPath_TrackSAngles = 2,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Damagemodel
{
    /// <summary>Normal</summary>
    Normal = 0,
    /// <summary>Doubling w/forgiveness</summary>
    DoublingWForgiveness = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum MeasureType
{
    /// <summary>Position</summary>
    Position = 0,
    /// <summary>Eye position</summary>
    EyePosition = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Sleepstate
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>Waiting for threat</summary>
    WaitingForThreat = 1,
    /// <summary>Waiting for PVS</summary>
    WaitingForPVS = 2,
    /// <summary>Waiting for input, ignore PVS</summary>
    WaitingForInputIgnorePVS = 3,
    /// <summary>Auto PVS</summary>
    AutoPVS = 4,
    /// <summary>Auto PVS after PVS</summary>
    AutoPVSAfterPVS = 5,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum Shadowquality
{
    /// <summary>Low</summary>
    Low = 0,
    /// <summary>High</summary>
    High = 1,
}

/// <summary>
/// FGD choices enum
/// </summary>
public enum FixupStyle
{
    /// <summary>Prefix</summary>
    Prefix = 0,
    /// <summary>Postfix</summary>
    Postfix = 1,
    /// <summary>None</summary>
    None = 2,
}

