using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.GameModes;

namespace VMFSharp.Tests;

public class ArenaMapTests
{
    #region Helper Methods
    
    /// <summary>
    /// Creates a valid Arena map with tiebreaker control point
    /// </summary>
    private static ArenaMap CreateValidArenaMap()
    {
        var map = new ArenaMap();
        
        // Add spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(-300, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(300, 0, 16), Team.Blue));
        
        // Add arena logic
        map.Entities.Add(new TfLogicArena
        {
            CapEnableDelay = 60 // Point unlocks after 60 seconds
        });
        
        // Add tiebreaker control point (locked at start)
        map.Entities.Add(new TeamControlPoint(new Vector3(0, 0, 8))
        {
            Targetname = "arena_cp",
            PointIndex = 0,
            PointDefaultOwner = PointDefaultOwner.Neither,
            PointStartLocked = CtfOvertime.Yes,
            PointPrintname = "Control Point"
        });
        
        // Add capture area
        var captureArea = new TriggerCaptureArea
        {
            AreaCapPoint = "arena_cp",
            AreaTimeToCap = 3
        };
        captureArea.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-64, -64, 0),
            new Vector3(64, 64, 128)));
        map.Entities.Add(captureArea);
        
        return map;
    }
    
    /// <summary>
    /// Creates a valid Arena map without control point (pure elimination)
    /// </summary>
    private static ArenaMap CreateValidEliminationArenaMap()
    {
        var map = new ArenaMap();
        
        // Add spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(-300, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(300, 0, 16), Team.Blue));
        
        // Add arena logic only (no control point)
        map.Entities.Add(new TfLogicArena());
        
        return map;
    }
    
    #endregion

    #region Valid Map Tests
    
    [Fact]
    public void ArenaMap_WithControlPoint_Validates()
    {
        var map = CreateValidArenaMap();
        
        var exception = Record.Exception(() => map.ToVmf());
        Assert.Null(exception);
    }
    
    [Fact]
    public void ArenaMap_PureElimination_ValidatesWithWarning()
    {
        var map = CreateValidEliminationArenaMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        // Should have warning about no control point
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("no control point"));
    }
    
    [Fact]
    public void ArenaMap_TryValidate_ReturnsTrue()
    {
        var map = CreateValidArenaMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        // No errors (may have warnings about locked point)
        Assert.DoesNotContain(errors, e => !e.Contains("Warning"));
    }
    
    #endregion
    
    #region Missing Entity Tests
    
    [Fact]
    public void ArenaMap_MissingArenaLogic_ThrowsError()
    {
        var map = CreateValidArenaMap();
        map.Entities.RemoveAll(e => e is TfLogicArena);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("tf_logic_arena", ex.Message);
    }
    
    [Fact]
    public void ArenaMap_MissingSpawns_ThrowsError()
    {
        var map = CreateValidArenaMap();
        map.Entities.RemoveAll(e => e is InfoPlayerTeamspawn);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("info_player_teamspawn"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("info_player_teamspawn"));
    }
    
    #endregion
    
    #region Control Point Validation Tests
    
    [Fact]
    public void ArenaMap_ControlPointNotNeutral_IncludesWarning()
    {
        var map = CreateValidArenaMap();
        
        var cp = map.Entities.OfType<TeamControlPoint>().First();
        cp.PointDefaultOwner = PointDefaultOwner.Red;
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("neutral"));
    }
    
    [Fact]
    public void ArenaMap_ControlPointNotLocked_IncludesWarning()
    {
        var map = CreateValidArenaMap();
        
        var cp = map.Entities.OfType<TeamControlPoint>().First();
        cp.PointStartLocked = CtfOvertime.No;
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("lock"));
    }
    
    [Fact]
    public void ArenaMap_ControlPointWithoutCaptureArea_ThrowsError()
    {
        var map = CreateValidArenaMap();
        map.Entities.RemoveAll(e => e is TriggerCaptureArea);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("trigger_capture_area", ex.Message);
    }
    
    [Fact]
    public void ArenaMap_CaptureAreaWithoutControlPoint_ThrowsError()
    {
        var map = CreateValidEliminationArenaMap();
        
        // Add capture area without control point
        var captureArea = new TriggerCaptureArea { AreaCapPoint = "nonexistent" };
        captureArea.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-64, -64, 0),
            new Vector3(64, 64, 128)));
        map.Entities.Add(captureArea);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("no team_control_point", ex.Message);
    }
    
    [Fact]
    public void ArenaMap_CaptureAreaWithoutGeometry_ThrowsError()
    {
        var map = CreateValidArenaMap();
        
        // Replace area with empty one
        map.Entities.RemoveAll(e => e is TriggerCaptureArea);
        map.Entities.Add(new TriggerCaptureArea { AreaCapPoint = "arena_cp" });
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    [Fact]
    public void ArenaMap_CaptureAreaNotLinked_IncludesWarning()
    {
        var map = CreateValidArenaMap();
        
        // Clear the link
        var area = map.Entities.OfType<TriggerCaptureArea>().First();
        area.AreaCapPoint = null;
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("AreaCapPoint"));
    }
    
    #endregion
    
    #region Spawn Room Tests
    
    [Fact]
    public void ArenaMap_WithSpawnRoomNoRegenerate_IncludesWarning()
    {
        var map = CreateValidArenaMap();
        
        // Add spawn room without regenerate
        var redRoom = new FuncRespawnroom { TeamNum = Team.Red };
        redRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-400, -64, 0),
            new Vector3(-200, 64, 128)));
        map.Entities.Add(redRoom);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("regenerate"));
    }
    
    [Fact]
    public void ArenaMap_WithSpawnRoomAndRegenerate_NoWarning()
    {
        var map = CreateValidArenaMap();
        
        // Add spawn room with regenerate
        var redRoom = new FuncRespawnroom { TeamNum = Team.Red };
        redRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-400, -64, 0),
            new Vector3(-200, 64, 128)));
        map.Entities.Add(redRoom);
        
        var redRegen = new FuncRegenerate { TeamNum = Team.Red };
        redRegen.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-400, -64, 0),
            new Vector3(-200, 64, 128)));
        map.Entities.Add(redRegen);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        // Should not have regeneration warning
        Assert.DoesNotContain(errors, e => e.Contains("regenerate") && !e.Contains("round start"));
    }
    
    #endregion
    
    #region Empty Map Tests
    
    [Fact]
    public void ArenaMap_EmptyMap_ReportsAllMissingRequirements()
    {
        var map = new ArenaMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        // Should have errors for: 2 spawns, arena logic
        Assert.True(errors.Count >= 3);
    }
    
    #endregion
}
