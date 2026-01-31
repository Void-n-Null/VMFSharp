// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Control Point
/// </summary>
public partial class TeamControlPoint : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "team_control_point";

    /// <summary>
    /// Locked means the point will not be available for capture until it is unlocked via its input.
    /// </summary>
    public CtfOvertime PointStartLocked { get; set; } = CtfOvertime.No;

    /// <summary>
    /// LOCALIZED name to print on the HUD.
    /// </summary>
    public string? PointPrintname { get; set; } = "TODO: Set Name";

    /// <summary>
    /// Used for grouping points together under a team_control_point_master (not using control point rounds).
    /// </summary>
    public int PointGroup { get; set; } = 0;

    /// <summary>
    /// Default Owner of the control point.
    /// </summary>
    public PointDefaultOwner PointDefaultOwner { get; set; } = PointDefaultOwner.Neither;

    /// <summary>
    /// Index of this point (must be unique).
    /// </summary>
    public int PointIndex { get; set; } = 0;

    /// <summary>
    /// Type of warning to issue to the team that owns the control point when the opposing team starts to capture it.
    /// </summary>
    public PointWarnOnCap PointWarnOnCap { get; set; } = PointWarnOnCap.NormalAnnouncements;

    /// <summary>
    /// Sound to be played when this point is being captured (if warn on capture is set).
    /// </summary>
    public string? PointWarnSound { get; set; } = "ControlPoint.CaptureWarn";

    /// <summary>
    /// Randomly set the owner of this point during a full restart of the map. The ratio of default owners among the points with this flag will be kept when selecting random owners.
    /// </summary>
    public CtfOvertime RandomOwnerOnRestart { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Time-based point value for RED.
    /// </summary>
    public int TeamTimedpoints2 { get; set; } = 0;

    /// <summary>
    /// Time-based point value for BLUE.
    /// </summary>
    public int TeamTimedpoints3 { get; set; } = 0;

    /// <summary>
    /// Sound made when point resets.
    /// </summary>
    public string? TeamCapsound0 { get; set; }

    /// <summary>
    /// Sound made when RED captures.
    /// </summary>
    public string? TeamCapsound2 { get; set; }

    /// <summary>
    /// Sound made when BLUE captures.
    /// </summary>
    public string? TeamCapsound3 { get; set; }

    /// <summary>
    /// Model when point reset.
    /// </summary>
    public string? TeamModel0 { get; set; } = "models/effects/cappoint_hologram.mdl";

    /// <summary>
    /// Model when RED owns the point.
    /// </summary>
    public string? TeamModel2 { get; set; } = "models/effects/cappoint_hologram.mdl";

    /// <summary>
    /// Model when BLUE owns the point.
    /// </summary>
    public string? TeamModel3 { get; set; } = "models/effects/cappoint_hologram.mdl";

    /// <summary>
    /// Reset model bodygroup
    /// </summary>
    public int TeamBodygroup0 { get; set; } = 3;

    /// <summary>
    /// RED model bodygroup
    /// </summary>
    public int TeamBodygroup2 { get; set; } = 1;

    /// <summary>
    /// BLUE model bodygroup
    /// </summary>
    public int TeamBodygroup3 { get; set; } = 1;

    /// <summary>
    /// HUD icon material when no one owns the point.
    /// </summary>
    public string? TeamIcon0 { get; set; } = "sprites/obj_icons/icon_obj_neutral";

    /// <summary>
    /// HUD icon material when RED owns the point.
    /// </summary>
    public string? TeamIcon2 { get; set; } = "sprites/obj_icons/icon_obj_red";

    /// <summary>
    /// HUD icon material when BLUE owns the point.
    /// </summary>
    public string? TeamIcon3 { get; set; } = "sprites/obj_icons/icon_obj_blu";

    /// <summary>
    /// HUD material that will overlay the icon when no one owns the point.
    /// </summary>
    public string? TeamOverlay0 { get; set; }

    /// <summary>
    /// HUD material that will overlay the icon when RED owns the point.
    /// </summary>
    public string? TeamOverlay2 { get; set; }

    /// <summary>
    /// HUD material that will overlay the icon when BLUE owns the point.
    /// </summary>
    public string? TeamOverlay3 { get; set; }

    /// <summary>
    /// The name of a previous capture point that RED must own to be able to capture this point. If empty, the team must own all points preceding this one. Pointing to itself means no previous point required.
    /// </summary>
    public string? TeamPreviouspoint20 { get; set; }

    /// <summary>
    /// The name of a second previous capture point that RED must own to be able to capture this point.
    /// </summary>
    public string? TeamPreviouspoint21 { get; set; }

    /// <summary>
    /// The name of a third previous capture point that RED must own to be able to capture this point.
    /// </summary>
    public string? TeamPreviouspoint22 { get; set; }

    /// <summary>
    /// The name of a previous capture point that BLUE must own to be able to capture this point. If empty, the team must own all points preceding this one. Pointing to itself means no previous point required.
    /// </summary>
    public string? TeamPreviouspoint30 { get; set; }

    /// <summary>
    /// The name of a second previous capture point that BLUE must own to be able to capture this point.
    /// </summary>
    public string? TeamPreviouspoint31 { get; set; }

    /// <summary>
    /// The name of a third previous capture point that BLUE must own to be able to capture this point.
    /// </summary>
    public string? TeamPreviouspoint32 { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Hide Control Point on HUD</summary>
    public bool HideControlPointOnHUD
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Start with model hidden</summary>
    public bool StartWithModelHidden
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Disable shadow</summary>
    public bool DisableShadow
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Disable sounds</summary>
    public bool DisableSounds
    {
        get => (SpawnFlags & 8) != 0;
        set => SpawnFlags = value ? SpawnFlags | 8 : SpawnFlags & ~8;
    }

    /// <summary>Bots should ignore</summary>
    public bool BotsShouldIgnore
    {
        get => (SpawnFlags & 16) != 0;
        set => SpawnFlags = value ? SpawnFlags | 16 : SpawnFlags & ~16;
    }

    /// <summary>Creates a new TeamControlPoint</summary>
    public TeamControlPoint() { }

    /// <summary>Creates a new TeamControlPoint at the specified position</summary>
    public TeamControlPoint(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "point_start_locked", PointStartLocked, CtfOvertime.No);
        WriteProperty(sb, indent, "point_printname", PointPrintname);
        WriteProperty(sb, indent, "point_group", PointGroup, 0);
        WriteProperty(sb, indent, "point_default_owner", PointDefaultOwner, PointDefaultOwner.Neither);
        WriteProperty(sb, indent, "point_index", PointIndex, 0);
        WriteProperty(sb, indent, "point_warn_on_cap", PointWarnOnCap, PointWarnOnCap.NormalAnnouncements);
        WriteProperty(sb, indent, "point_warn_sound", PointWarnSound);
        WriteProperty(sb, indent, "random_owner_on_restart", RandomOwnerOnRestart, CtfOvertime.No);
        WriteProperty(sb, indent, "team_timedpoints_2", TeamTimedpoints2, 0);
        WriteProperty(sb, indent, "team_timedpoints_3", TeamTimedpoints3, 0);
        WriteProperty(sb, indent, "team_capsound_0", TeamCapsound0);
        WriteProperty(sb, indent, "team_capsound_2", TeamCapsound2);
        WriteProperty(sb, indent, "team_capsound_3", TeamCapsound3);
        WriteProperty(sb, indent, "team_model_0", TeamModel0);
        WriteProperty(sb, indent, "team_model_2", TeamModel2);
        WriteProperty(sb, indent, "team_model_3", TeamModel3);
        WriteProperty(sb, indent, "team_bodygroup_0", TeamBodygroup0, 3);
        WriteProperty(sb, indent, "team_bodygroup_2", TeamBodygroup2, 1);
        WriteProperty(sb, indent, "team_bodygroup_3", TeamBodygroup3, 1);
        WriteProperty(sb, indent, "team_icon_0", TeamIcon0);
        WriteProperty(sb, indent, "team_icon_2", TeamIcon2);
        WriteProperty(sb, indent, "team_icon_3", TeamIcon3);
        WriteProperty(sb, indent, "team_overlay_0", TeamOverlay0);
        WriteProperty(sb, indent, "team_overlay_2", TeamOverlay2);
        WriteProperty(sb, indent, "team_overlay_3", TeamOverlay3);
        WriteProperty(sb, indent, "team_previouspoint_2_0", TeamPreviouspoint20);
        WriteProperty(sb, indent, "team_previouspoint_2_1", TeamPreviouspoint21);
        WriteProperty(sb, indent, "team_previouspoint_2_2", TeamPreviouspoint22);
        WriteProperty(sb, indent, "team_previouspoint_3_0", TeamPreviouspoint30);
        WriteProperty(sb, indent, "team_previouspoint_3_1", TeamPreviouspoint31);
        WriteProperty(sb, indent, "team_previouspoint_3_2", TeamPreviouspoint32);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
