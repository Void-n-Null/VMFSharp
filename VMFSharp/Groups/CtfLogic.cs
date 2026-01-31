using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// Global CTF game logic entities, including:
/// - tf_gamerules with CTF overtime enabled
/// - logic_auto for setting goal strings and stalemate behavior
/// - team_control_point_master (required even for CTF)
/// 
/// Only one of these should exist per map.
/// 
/// Based on the ABS Gametype Library CTF setup.
/// </summary>
public class CtfLogic : EntityGroup
{
    #region Configuration Properties

    /// <summary>
    /// Whether to enable overtime when one team has the other's flag.
    /// Default is true.
    /// </summary>
    public bool EnableOvertime { get; set; } = true;
    
    /// <summary>
    /// Whether to enable stalemate on time limit.
    /// Default is true.
    /// </summary>
    public bool StalemateOnTimelimit { get; set; } = true;
    
    /// <summary>
    /// Goal string shown to RED team at round start.
    /// </summary>
    public string RedGoalString { get; set; } = "#CTF_RedTeam_Instructions";
    
    /// <summary>
    /// Goal string shown to BLU team at round start.
    /// </summary>
    public string BlueGoalString { get; set; } = "#CTF_BlueTeam_Instructions";
    
    /// <summary>
    /// Whether to include the team_control_point_master entity.
    /// Some maps require this even for CTF mode.
    /// </summary>
    public bool IncludeControlPointMaster { get; set; } = true;

    #endregion

    /// <summary>
    /// Creates a new CTF logic group.
    /// </summary>
    public CtfLogic()
    {
        NamePrefix = "ctf_";
    }

    /// <inheritdoc/>
    public override void Build()
    {
        Entities.Clear();
        Solids.Clear();
        
        // TF Gamerules
        var gamerules = new TfGamerules
        {
            Targetname = TransformName("gamerules"),
            CtfOvertime = EnableOvertime ? CtfOvertime.Yes : CtfOvertime.No
        };
        gamerules.Origin = TransformPosition(new Vector3(0, 0, 128));
        Entities.Add(gamerules);
        
        // Logic Auto for round start
        var logicAuto = new LogicAuto
        {
            OnlyOnce = true
        };
        logicAuto.Origin = TransformPosition(new Vector3(32, 0, 128));
        
        // Set goal strings
        logicAuto.Connections.Add(new EntityConnection(
            "OnMultiNewRound", TransformName("gamerules"), "SetRedTeamGoalString", RedGoalString));
        logicAuto.Connections.Add(new EntityConnection(
            "OnMultiNewRound", TransformName("gamerules"), "SetBlueTeamGoalString", BlueGoalString));
        
        // Set stalemate behavior
        if (StalemateOnTimelimit)
        {
            logicAuto.Connections.Add(new EntityConnection(
                "OnMultiNewRound", TransformName("gamerules"), "SetStalemateOnTimelimit", "1"));
        }
        
        Entities.Add(logicAuto);
        
        // Team Control Point Master (some CTF maps need this)
        if (IncludeControlPointMaster)
        {
            var master = new TeamControlPointMaster
            {
                Targetname = TransformName("master"),
                CustomPositionX = -1,
                CustomPositionY = -1,
                TeamBaseIcon2 = "sprites/obj_icons/icon_base_red",
                TeamBaseIcon3 = "sprites/obj_icons/icon_base_blu"
            };
            master.Origin = TransformPosition(new Vector3(-32, 0, 128));
            Entities.Add(master);
        }
    }
}
