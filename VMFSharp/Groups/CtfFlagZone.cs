using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// A CTF flag zone setup for one team, including:
/// - The team's intelligence/flag (item_teamflag)
/// - The team's capture zone (func_capturezone) where they bring the enemy's flag to score
/// 
/// Place this group at each team's intel room. The flag and capture zone
/// are positioned relative to the group's origin.
/// 
/// Based on the ABS Gametype Library CTF setup.
/// </summary>
public class CtfFlagZone : EntityGroup
{
    #region Configuration Properties

    /// <summary>
    /// The team this flag zone belongs to.
    /// </summary>
    public Team Team { get; set; } = Team.Red;
    
    /// <summary>
    /// Time in seconds before a dropped flag returns to base.
    /// Default is 60 seconds.
    /// </summary>
    public int FlagReturnTime { get; set; } = 60;
    
    /// <summary>
    /// Offset from group origin where the flag is placed.
    /// Default places flag at the group's origin.
    /// </summary>
    public Vector3 FlagOffset { get; set; } = new Vector3(0, 0, 16);
    
    /// <summary>
    /// Offset from group origin where the capture zone is centered.
    /// Default places capture zone at the same location as the flag.
    /// </summary>
    public Vector3 CaptureZoneOffset { get; set; } = Vector3.Zero;
    
    /// <summary>
    /// Size of the capture zone in X/Y dimensions.
    /// Default is 128 units (64 from center in each direction).
    /// </summary>
    public float CaptureZoneSize { get; set; } = 128f;
    
    /// <summary>
    /// Height of the capture zone.
    /// Default is 96 units.
    /// </summary>
    public float CaptureZoneHeight { get; set; } = 96f;
    
    /// <summary>
    /// Whether to use trail effects when the flag is carried.
    /// </summary>
    public bool UseTrailEffect { get; set; } = true;
    
    /// <summary>
    /// Custom model for the flag. Leave null for default briefcase.
    /// </summary>
    public string? FlagModel { get; set; }

    #endregion

    /// <summary>
    /// Creates a new CTF flag zone for the specified team.
    /// </summary>
    public CtfFlagZone(Team team)
    {
        Team = team;
        NamePrefix = team == Team.Red ? "red_" : "blu_";
    }
    
    /// <summary>
    /// Creates a new CTF flag zone defaulting to Red team.
    /// </summary>
    public CtfFlagZone() : this(Team.Red) { }

    /// <inheritdoc/>
    public override void Build()
    {
        Entities.Clear();
        Solids.Clear();
        
        var halfSize = CaptureZoneSize / 2f;
        
        // Team's flag (intelligence)
        var flag = new ItemTeamflag(TransformPosition(FlagOffset), Team)
        {
            Targetname = TransformName("flag"),
            ReturnTime = FlagReturnTime,
            TrailEffect = UseTrailEffect ? TrailEffect.AllEffects : TrailEffect.None,
            NeutralType = NeutralType.Default30Seconds,
            ReturnBetweenWaves = CtfOvertime.Yes,
            GameType = GameType.CTF
        };
        
        if (!string.IsNullOrEmpty(FlagModel))
            flag.FlagModel = FlagModel;
        
        Entities.Add(flag);
        
        // Capture zone (where this team brings enemy flag)
        var captureZone = new FuncCapturezone
        {
            Targetname = TransformName("capturezone"),
            TeamNum = Team,
            Capturepoint = 1
        };
        
        // Add trigger brush
        var localMin = CaptureZoneOffset + new Vector3(-halfSize, -halfSize, 0);
        var localMax = CaptureZoneOffset + new Vector3(halfSize, halfSize, CaptureZoneHeight);
        
        captureZone.Solids.Add(EntityBrush.CreateTransformedBox(
            localMin, localMax, Position, Rotation, "TOOLS/TOOLSTRIGGER"));
        
        Entities.Add(captureZone);
    }
    
    /// <summary>
    /// Creates a Red team flag zone at the specified position.
    /// </summary>
    public static CtfFlagZone Red(Vector3 position)
    {
        var zone = new CtfFlagZone(Team.Red);
        zone.At(position);
        return zone;
    }
    
    /// <summary>
    /// Creates a Blue team flag zone at the specified position.
    /// </summary>
    public static CtfFlagZone Blue(Vector3 position)
    {
        var zone = new CtfFlagZone(Team.Blue);
        zone.At(position);
        return zone;
    }
}
