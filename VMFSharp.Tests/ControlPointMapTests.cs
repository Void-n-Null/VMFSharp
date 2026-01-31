using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.GameModes;

namespace VMFSharp.Tests;

public class ControlPointMapTests
{
    #region Helper Methods
    
    /// <summary>
    /// Creates a valid symmetric 3CP map for testing
    /// </summary>
    private static ControlPointMap CreateValid3CPMap()
    {
        var map = new ControlPointMap { Style = ControlPointStyle.Symmetric };
        
        // Add spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(-500, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(500, 0, 16), Team.Blue));
        
        // Add control point master
        map.Entities.Add(new TeamControlPointMaster { Caplayout = "1,0 2" });
        
        // Add 3 control points
        map.Entities.Add(new TeamControlPoint(new Vector3(-200, 0, 8))
        {
            Targetname = "cp_red",
            PointIndex = 0,
            PointDefaultOwner = PointDefaultOwner.Red,
            PointPrintname = "Red Base"
        });
        
        map.Entities.Add(new TeamControlPoint(new Vector3(0, 0, 8))
        {
            Targetname = "cp_mid",
            PointIndex = 1,
            PointDefaultOwner = PointDefaultOwner.Neither,
            PointPrintname = "Middle"
        });
        
        map.Entities.Add(new TeamControlPoint(new Vector3(200, 0, 8))
        {
            Targetname = "cp_blue",
            PointIndex = 2,
            PointDefaultOwner = PointDefaultOwner.Blue,
            PointPrintname = "Blue Base"
        });
        
        // Add capture areas with geometry
        AddCaptureArea(map, "cp_red", new Vector3(-200, 0, 0));
        AddCaptureArea(map, "cp_mid", new Vector3(0, 0, 0));
        AddCaptureArea(map, "cp_blue", new Vector3(200, 0, 0));
        
        return map;
    }
    
    /// <summary>
    /// Creates a valid Attack/Defend map for testing
    /// </summary>
    private static ControlPointMap CreateValidADMap()
    {
        var map = new ControlPointMap { Style = ControlPointStyle.AttackDefend };
        
        // Add spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(-500, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(500, 0, 16), Team.Blue));
        
        // Add control point master
        map.Entities.Add(new TeamControlPointMaster());
        
        // Add 2 control points (both owned by Red, defending)
        map.Entities.Add(new TeamControlPoint(new Vector3(-100, 0, 8))
        {
            Targetname = "cp_a",
            PointIndex = 0,
            PointDefaultOwner = PointDefaultOwner.Red,
            PointPrintname = "Point A",
            PointStartLocked = CtfOvertime.No
        });
        
        map.Entities.Add(new TeamControlPoint(new Vector3(100, 0, 8))
        {
            Targetname = "cp_b",
            PointIndex = 1,
            PointDefaultOwner = PointDefaultOwner.Red,
            PointPrintname = "Point B",
            PointStartLocked = CtfOvertime.Yes // Locked until A is capped
        });
        
        // Add capture areas with geometry
        AddCaptureArea(map, "cp_a", new Vector3(-100, 0, 0));
        AddCaptureArea(map, "cp_b", new Vector3(100, 0, 0));
        
        return map;
    }
    
    private static void AddCaptureArea(ControlPointMap map, string targetname, Vector3 position)
    {
        var area = new TriggerCaptureArea
        {
            AreaCapPoint = targetname,
            AreaTimeToCap = 5
        };
        area.Solids.Add(EntityBrush.CreateBox(
            position + new Vector3(-64, -64, 0),
            position + new Vector3(64, 64, 128)));
        map.Entities.Add(area);
    }
    
    #endregion

    #region Valid Map Tests
    
    [Fact]
    public void ControlPointMap_Valid3CP_Validates()
    {
        var map = CreateValid3CPMap();
        
        var exception = Record.Exception(() => map.ToVmf());
        Assert.Null(exception);
    }
    
    [Fact]
    public void ControlPointMap_ValidAD_Validates()
    {
        var map = CreateValidADMap();
        
        var exception = Record.Exception(() => map.ToVmf());
        Assert.Null(exception);
    }
    
    [Fact]
    public void ControlPointMap_TryValidate_ReturnsTrue()
    {
        var map = CreateValid3CPMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        // May have warnings about spawn rooms (optional for CP maps)
        Assert.DoesNotContain(errors, e => !e.Contains("Warning"));
    }
    
    #endregion
    
    #region Missing Entity Tests
    
    [Fact]
    public void ControlPointMap_MissingMaster_ThrowsError()
    {
        var map = CreateValid3CPMap();
        map.Entities.RemoveAll(e => e is TeamControlPointMaster);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("team_control_point_master", ex.Message);
    }
    
    [Fact]
    public void ControlPointMap_MissingAllControlPoints_ThrowsError()
    {
        var map = CreateValid3CPMap();
        map.Entities.RemoveAll(e => e is TeamControlPoint);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("team_control_point", ex.Message);
    }
    
    [Fact]
    public void ControlPointMap_MissingCaptureAreas_ThrowsError()
    {
        var map = CreateValid3CPMap();
        map.Entities.RemoveAll(e => e is TriggerCaptureArea);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("trigger_capture_area", ex.Message);
    }
    
    [Fact]
    public void ControlPointMap_MissingSpawns_ThrowsError()
    {
        var map = CreateValid3CPMap();
        map.Entities.RemoveAll(e => e is InfoPlayerTeamspawn);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("info_player_teamspawn"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("info_player_teamspawn"));
    }
    
    #endregion
    
    #region Control Point Validation Tests
    
    [Fact]
    public void ControlPointMap_DuplicatePointIndex_ThrowsError()
    {
        var map = CreateValid3CPMap();
        
        // Change the third point to have same index as first
        var bluePoint = map.Entities.OfType<TeamControlPoint>().First(p => p.Targetname == "cp_blue");
        bluePoint.PointIndex = 0; // Duplicate!
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("duplicate", ex.Message.ToLower());
    }
    
    [Fact]
    public void ControlPointMap_ControlPointWithoutTargetname_ThrowsError()
    {
        var map = CreateValid3CPMap();
        
        // Add a point without targetname
        map.Entities.Add(new TeamControlPoint(new Vector3(300, 0, 8))
        {
            PointIndex = 3,
            PointDefaultOwner = PointDefaultOwner.Neither
        });
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("targetname", ex.Message.ToLower());
    }
    
    [Fact]
    public void ControlPointMap_CaptureAreaWithoutLink_IncludesWarning()
    {
        var map = CreateValid3CPMap();
        
        // Add unlinked capture area
        var unlinked = new TriggerCaptureArea();
        unlinked.Solids.Add(EntityBrush.CreateBox(
            new Vector3(400, -64, 0),
            new Vector3(528, 64, 128)));
        map.Entities.Add(unlinked);
        
        var isValid = map.TryValidate(out var errors);
        
        // Should have a warning about unlinked area
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("AreaCapPoint"));
    }
    
    [Fact]
    public void ControlPointMap_ControlPointWithoutMatchingArea_ThrowsError()
    {
        var map = CreateValid3CPMap();
        
        // Remove one capture area
        var midArea = map.Entities.OfType<TriggerCaptureArea>().First(a => a.AreaCapPoint == "cp_mid");
        map.Entities.Remove(midArea);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("cp_mid", ex.Message);
        Assert.Contains("no matching trigger_capture_area", ex.Message);
    }
    
    #endregion
    
    #region Symmetric Layout Tests
    
    [Fact]
    public void ControlPointMap_Symmetric_EvenPointCount_IncludesWarning()
    {
        var map = CreateValid3CPMap();
        
        // Add a 4th point (even number)
        map.Entities.Add(new TeamControlPoint(new Vector3(300, 0, 8))
        {
            Targetname = "cp_extra",
            PointIndex = 3,
            PointDefaultOwner = PointDefaultOwner.Blue
        });
        AddCaptureArea(map, "cp_extra", new Vector3(300, 0, 0));
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid); // Still valid
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("odd number"));
    }
    
    [Fact]
    public void ControlPointMap_Symmetric_MiddleNotNeutral_IncludesWarning()
    {
        var map = CreateValid3CPMap();
        
        // Make middle point owned by Red
        var midPoint = map.Entities.OfType<TeamControlPoint>().First(p => p.Targetname == "cp_mid");
        midPoint.PointDefaultOwner = PointDefaultOwner.Red;
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid); // Still valid
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("middle point") && e.Contains("neutral"));
    }
    
    [Fact]
    public void ControlPointMap_Symmetric_LessThan3Points_IncludesWarning()
    {
        var map = new ControlPointMap { Style = ControlPointStyle.Symmetric };
        
        // Add spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(-500, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(500, 0, 16), Team.Blue));
        
        // Add master and only 1 control point
        map.Entities.Add(new TeamControlPointMaster());
        map.Entities.Add(new TeamControlPoint(new Vector3(0, 0, 8))
        {
            Targetname = "cp_only",
            PointIndex = 0,
            PointDefaultOwner = PointDefaultOwner.Neither
        });
        AddCaptureArea(map, "cp_only", new Vector3(0, 0, 0));
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid); // Still valid (like KOTH)
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("at least 3"));
    }
    
    #endregion
    
    #region Attack/Defend Layout Tests
    
    [Fact]
    public void ControlPointMap_AD_NeutralPoints_IncludesWarning()
    {
        var map = CreateValidADMap();
        
        // Make first point neutral
        var pointA = map.Entities.OfType<TeamControlPoint>().First(p => p.Targetname == "cp_a");
        pointA.PointDefaultOwner = PointDefaultOwner.Neither;
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid); // Still valid
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("neutral"));
    }
    
    [Fact]
    public void ControlPointMap_AD_NoLockedPoints_IncludesWarning()
    {
        var map = CreateValidADMap();
        
        // Unlock all points
        foreach (var point in map.Entities.OfType<TeamControlPoint>())
        {
            point.PointStartLocked = CtfOvertime.No;
        }
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid); // Still valid
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("lock"));
    }
    
    #endregion
    
    #region Capture Area Geometry Tests
    
    [Fact]
    public void ControlPointMap_CaptureAreaWithoutGeometry_ThrowsError()
    {
        var map = CreateValid3CPMap();
        
        // Replace one area with empty one
        var midArea = map.Entities.OfType<TriggerCaptureArea>().First(a => a.AreaCapPoint == "cp_mid");
        map.Entities.Remove(midArea);
        map.Entities.Add(new TriggerCaptureArea { AreaCapPoint = "cp_mid" }); // No geometry
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    #endregion
    
    #region Empty Map Tests
    
    [Fact]
    public void ControlPointMap_EmptyMap_ReportsAllMissingRequirements()
    {
        var map = new ControlPointMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        // Should have errors for: 2 spawns, master, control points, capture areas
        Assert.True(errors.Count >= 4);
    }
    
    #endregion
}
