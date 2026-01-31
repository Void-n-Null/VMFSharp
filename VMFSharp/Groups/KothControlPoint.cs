using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// A complete KOTH control point setup including:
/// - Control point entity
/// - Capture area trigger
/// - Visual prop (cap point base)
/// - tf_logic_koth entity
/// - tf_gamerules entity
/// - logic_auto for round start events
/// 
/// Based on the ABS Gametype Library KOTH setup.
/// </summary>
public class KothControlPoint : EntityGroup
{
    #region Configuration Properties

    /// <summary>
    /// The display name for the control point (shown in HUD).
    /// Use localization tokens like "#koth_viaduct_cap" or plain text.
    /// </summary>
    public string PointName { get; set; } = "Control Point";
    
    /// <summary>
    /// Time in seconds it takes to capture the point.
    /// </summary>
    public float CaptureTime { get; set; } = 12f;
    
    /// <summary>
    /// Timer length in seconds (how long a team must hold the point to win).
    /// Default is 180 (3 minutes).
    /// </summary>
    public int TimerLength { get; set; } = 180;
    
    /// <summary>
    /// Time in seconds before the point unlocks at round start.
    /// Default is 30 seconds.
    /// </summary>
    public int UnlockPointDelay { get; set; } = 30;
    
    /// <summary>
    /// Size of the capture area in X/Y dimensions.
    /// Default is 224 (112 units from center in each direction).
    /// </summary>
    public float CaptureAreaSize { get; set; } = 224f;
    
    /// <summary>
    /// Height of the capture area.
    /// Default is 128 units.
    /// </summary>
    public float CaptureAreaHeight { get; set; } = 128f;
    
    /// <summary>
    /// Respawn wave time for the team that owns the point.
    /// Default is 8 seconds.
    /// </summary>
    public int OwningTeamRespawnTime { get; set; } = 8;
    
    /// <summary>
    /// Respawn wave time for the team that doesn't own the point.
    /// Default is 4 seconds (faster to encourage attacking).
    /// </summary>
    public int AttackingTeamRespawnTime { get; set; } = 4;
    
    /// <summary>
    /// Initial respawn time for both teams at round start.
    /// Default is 6 seconds.
    /// </summary>
    public int InitialRespawnTime { get; set; } = 6;
    
    /// <summary>
    /// Whether to include the visual cap point base prop.
    /// </summary>
    public bool IncludeCapPointProp { get; set; } = true;
    
    /// <summary>
    /// Whether to include tf_logic_koth (set to false if you already have one).
    /// </summary>
    public bool IncludeKothLogic { get; set; } = true;
    
    /// <summary>
    /// Whether to include tf_gamerules (set to false if you already have one).
    /// </summary>
    public bool IncludeGamerules { get; set; } = true;
    
    /// <summary>
    /// Whether to include the logic_auto for round start events.
    /// </summary>
    public bool IncludeLogicAuto { get; set; } = true;

    #endregion

    /// <summary>
    /// Creates a new KOTH control point group.
    /// </summary>
    public KothControlPoint()
    {
        // Default naming prefix
        NamePrefix = "koth_";
    }

    /// <inheritdoc/>
    public override void Build()
    {
        Entities.Clear();
        Solids.Clear();
        
        var halfSize = CaptureAreaSize / 2f;
        
        // Control Point Entity
        var controlPoint = new TeamControlPoint(TransformPosition(new Vector3(0, 0, 4)))
        {
            Targetname = TransformName("cp"),
            PointPrintname = PointName,
            PointDefaultOwner = PointDefaultOwner.Neither,
            PointIndex = 0,
            DisableShadow = true,
            TeamModel0 = "models/effects/cappoint_hologram.mdl",
            TeamModel2 = "models/effects/cappoint_hologram.mdl",
            TeamModel3 = "models/effects/cappoint_hologram.mdl",
            TeamBodygroup0 = 3,
            TeamBodygroup2 = 1,
            TeamBodygroup3 = 1,
            TeamIcon0 = "sprites/obj_icons/icon_obj_neutral",
            TeamIcon2 = "sprites/obj_icons/icon_obj_red",
            TeamIcon3 = "sprites/obj_icons/icon_obj_blu",
            PointWarnSound = "ControlPoint.CaptureWarn"
        };
        Entities.Add(controlPoint);
        
        // Capture Area Trigger
        var captureArea = new TriggerCaptureArea
        {
            AreaCapPoint = TransformName("cp"),
            AreaTimeToCap = (int)CaptureTime,
            TeamCancap2 = CtfOvertime.Yes,
            TeamCancap3 = CtfOvertime.Yes,
            TeamNumcap2 = 1,
            TeamNumcap3 = 1,
            TeamStartcap2 = 1,
            TeamStartcap3 = 1
        };
        
        // Add connections for respawn time changes and prop skin
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam1", TransformName("prop"), "Skin", "1"));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam2", TransformName("prop"), "Skin", "2"));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam1", TransformName("gamerules"), "SetRedKothClockActive", ""));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam2", TransformName("gamerules"), "SetBlueKothClockActive", ""));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam1", TransformName("gamerules"), "SetRedTeamRespawnWaveTime", OwningTeamRespawnTime.ToString()));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam1", TransformName("gamerules"), "SetBlueTeamRespawnWaveTime", AttackingTeamRespawnTime.ToString()));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam2", TransformName("gamerules"), "SetBlueTeamRespawnWaveTime", OwningTeamRespawnTime.ToString()));
        captureArea.Connections.Add(new EntityConnection(
            "OnCapTeam2", TransformName("gamerules"), "SetRedTeamRespawnWaveTime", AttackingTeamRespawnTime.ToString()));
        
        // Add brush geometry for capture area - properly rotated
        var localMin = new Vector3(-halfSize, -halfSize, 0);
        var localMax = new Vector3(halfSize, halfSize, CaptureAreaHeight);
        captureArea.Solids.Add(EntityBrush.CreateTransformedBox(
            localMin, localMax, Position, Rotation, "TOOLS/TOOLSTRIGGER"));
        Entities.Add(captureArea);
        
        // Visual Cap Point Prop
        if (IncludeCapPointProp)
        {
            var prop = new PropDynamic(TransformPosition(Vector3.Zero), "models/props_gameplay/cap_point_base.mdl")
            {
                Targetname = TransformName("prop"),
                Skin = 0,
                Solid = PropCollision.VPhysics,
                DisableShadows = true
            };
            Entities.Add(prop);
        }
        
        // KOTH Logic Entity
        if (IncludeKothLogic)
        {
            var kothLogic = new TfLogicKoth
            {
                TimerLength = TimerLength,
                UnlockPoint = UnlockPointDelay
            };
            kothLogic.Origin = TransformPosition(new Vector3(0, -halfSize - 32, 144));
            Entities.Add(kothLogic);
        }
        
        // Game Rules Entity
        if (IncludeGamerules)
        {
            var gamerules = new TfGamerules
            {
                Targetname = TransformName("gamerules"),
                CtfOvertime = CtfOvertime.Yes
            };
            gamerules.Origin = TransformPosition(new Vector3(0, -halfSize - 32, 160));
            Entities.Add(gamerules);
        }
        
        // Logic Auto for round start
        if (IncludeLogicAuto)
        {
            var logicAuto = new LogicAuto
            {
                OnlyOnce = true
            };
            logicAuto.Origin = TransformPosition(new Vector3(32, -halfSize - 32, 160));
            
            // Set initial respawn times and goal strings
            logicAuto.Connections.Add(new EntityConnection(
                "OnMultiNewRound", TransformName("gamerules"), "SetRedTeamRespawnWaveTime", InitialRespawnTime.ToString()));
            logicAuto.Connections.Add(new EntityConnection(
                "OnMultiNewRound", TransformName("gamerules"), "SetBlueTeamRespawnWaveTime", InitialRespawnTime.ToString()));
            logicAuto.Connections.Add(new EntityConnection(
                "OnMultiNewRound", TransformName("gamerules"), "SetRedTeamGoalString", "#koth_setup_goal"));
            logicAuto.Connections.Add(new EntityConnection(
                "OnMultiNewRound", TransformName("gamerules"), "SetBlueTeamGoalString", "#koth_setup_goal"));
            
            Entities.Add(logicAuto);
        }
    }
}
