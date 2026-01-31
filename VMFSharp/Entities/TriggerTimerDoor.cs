// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger that will open/close the door base filtered objects.
/// </summary>
public partial class TriggerTimerDoor : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_timer_door";

    /// <summary>
    /// Name of the door entity the trigger is attaching to.
    /// </summary>
    public string? DoorName { get; set; }

    /// <summary>
    /// Name of the control point this area is linked to.
    /// </summary>
    public string? AreaCapPoint { get; set; }

    /// <summary>
    /// Can RED Cap?
    /// </summary>
    public CtfOvertime TeamCancap2 { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Can BLUE Cap?
    /// </summary>
    public CtfOvertime TeamCancap3 { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Number of RED players to start capping
    /// </summary>
    public int TeamStartcap2 { get; set; } = 1;

    /// <summary>
    /// Number of BLUE players to start capping
    /// </summary>
    public int TeamStartcap3 { get; set; } = 1;

    /// <summary>
    /// Number of RED players to cap
    /// </summary>
    public int TeamNumcap2 { get; set; } = 1;

    /// <summary>
    /// Number of BLUE players to cap
    /// </summary>
    public int TeamNumcap3 { get; set; } = 1;

    /// <summary>
    /// Adjust the minimum respawn time for the red team by this amount (in seconds) when red captures this point. If the red team owns this point when blue captures it, this adjustment is reversed.
    /// </summary>
    public int TeamSpawn2 { get; set; } = 0;

    /// <summary>
    /// Adjust the minimum respawn time for the blue team by this amount (in seconds) when blue captures this point. If the blue team owns this point when red captures it, this adjustment is reversed.
    /// </summary>
    public int TeamSpawn3 { get; set; } = 0;

    /// <summary>
    /// Time to cap (sec)
    /// </summary>
    public int AreaTimeToCap { get; set; } = 5;

    /// <summary>Creates a new TriggerTimerDoor</summary>
    public TriggerTimerDoor() { }

    /// <summary>Creates a new TriggerTimerDoor at the specified position</summary>
    public TriggerTimerDoor(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "door_name", DoorName);
        WriteProperty(sb, indent, "area_cap_point", AreaCapPoint);
        WriteProperty(sb, indent, "team_cancap_2", TeamCancap2, CtfOvertime.Yes);
        WriteProperty(sb, indent, "team_cancap_3", TeamCancap3, CtfOvertime.Yes);
        WriteProperty(sb, indent, "team_startcap_2", TeamStartcap2, 1);
        WriteProperty(sb, indent, "team_startcap_3", TeamStartcap3, 1);
        WriteProperty(sb, indent, "team_numcap_2", TeamNumcap2, 1);
        WriteProperty(sb, indent, "team_numcap_3", TeamNumcap3, 1);
        WriteProperty(sb, indent, "team_spawn_2", TeamSpawn2, 0);
        WriteProperty(sb, indent, "team_spawn_3", TeamSpawn3, 0);
        WriteProperty(sb, indent, "area_time_to_cap", AreaTimeToCap, 5);
    }
}
