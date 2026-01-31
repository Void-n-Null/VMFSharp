using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.GameModes;

namespace VMFSharp.Tests;

public class CTFMapTests
{
    #region Helper Methods
    
    /// <summary>
    /// Creates a fully valid CTF map for testing
    /// </summary>
    private static CTFMap CreateValidCTFMap()
    {
        var map = new CTFMap();
        
        // Add spawns (above 8 units)
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(100, 0, 16), Team.Blue));
        
        // Add spawn rooms with geometry
        var redRoom = new FuncRespawnroom { TeamNum = Team.Red };
        redRoom.Solids.Add(EntityBrush.CreateBox(new Vector3(-64, -64, 0), new Vector3(64, 64, 128)));
        map.Entities.Add(redRoom);
        
        var blueRoom = new FuncRespawnroom { TeamNum = Team.Blue };
        blueRoom.Solids.Add(EntityBrush.CreateBox(new Vector3(64, -64, 0), new Vector3(192, 64, 128)));
        map.Entities.Add(blueRoom);
        
        // Add regenerate zones with geometry
        var redRegen = new FuncRegenerate { TeamNum = Team.Red };
        redRegen.Solids.Add(EntityBrush.CreateBox(new Vector3(-64, -64, 0), new Vector3(64, 64, 128)));
        map.Entities.Add(redRegen);
        
        var blueRegen = new FuncRegenerate { TeamNum = Team.Blue };
        blueRegen.Solids.Add(EntityBrush.CreateBox(new Vector3(64, -64, 0), new Vector3(192, 64, 128)));
        map.Entities.Add(blueRegen);
        
        // Add flags
        map.Entities.Add(new ItemTeamflag(new Vector3(0, 0, 8), Team.Red));
        map.Entities.Add(new ItemTeamflag(new Vector3(100, 0, 8), Team.Blue));
        
        // Add capture zones with geometry
        var redZone = new FuncCapturezone { TeamNum = Team.Red };
        redZone.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-64, -64, 0),
            new Vector3(64, 64, 128)));
        map.Entities.Add(redZone);
        
        var blueZone = new FuncCapturezone { TeamNum = Team.Blue };
        blueZone.Solids.Add(EntityBrush.CreateBox(
            new Vector3(64, -64, 0),
            new Vector3(192, 64, 128)));
        map.Entities.Add(blueZone);
        
        return map;
    }
    
    #endregion

    #region Valid Map Tests
    
    [Fact]
    public void CTFMap_WithAllRequirements_Validates()
    {
        var map = CreateValidCTFMap();
        
        // Should not throw
        var exception = Record.Exception(() => map.ToVmf());
        Assert.Null(exception);
    }
    
    [Fact]
    public void CTFMap_WithAllRequirements_TryValidateReturnsTrue()
    {
        var map = CreateValidCTFMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Empty(errors);
    }
    
    [Fact]
    public void CTFMap_TryValidateCanBeCalledDirectly()
    {
        var map = CreateValidCTFMap();
        
        // Should return true and no errors when valid
        var isValid = map.TryValidate(out var errors);
        Assert.True(isValid);
        Assert.Empty(errors);
    }
    
    #endregion
    
    #region Missing Spawn Tests
    
    [Fact]
    public void CTFMap_MissingRedSpawn_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove red spawn
        var redSpawn = map.Entities.OfType<InfoPlayerTeamspawn>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redSpawn);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("info_player_teamspawn", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBlueSpawn_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove blue spawn
        var blueSpawn = map.Entities.OfType<InfoPlayerTeamspawn>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueSpawn);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("info_player_teamspawn", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBothSpawns_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        // Remove both spawns
        map.Entities.RemoveAll(e => e is InfoPlayerTeamspawn);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("info_player_teamspawn"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("info_player_teamspawn"));
    }
    
    #endregion
    
    #region Missing Flag Tests
    
    [Fact]
    public void CTFMap_MissingRedFlag_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove red flag
        var redFlag = map.Entities.OfType<ItemTeamflag>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redFlag);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("item_teamflag", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBlueFlag_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove blue flag
        var blueFlag = map.Entities.OfType<ItemTeamflag>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueFlag);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("item_teamflag", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBothFlags_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        // Remove both flags
        map.Entities.RemoveAll(e => e is ItemTeamflag);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("item_teamflag"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("item_teamflag"));
    }
    
    #endregion
    
    #region Missing Capture Zone Tests
    
    [Fact]
    public void CTFMap_MissingRedCaptureZone_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove red capture zone
        var redZone = map.Entities.OfType<FuncCapturezone>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redZone);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("func_capturezone", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBlueCaptureZone_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Remove blue capture zone
        var blueZone = map.Entities.OfType<FuncCapturezone>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueZone);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("func_capturezone", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBothCaptureZones_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        // Remove both capture zones
        map.Entities.RemoveAll(e => e is FuncCapturezone);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("func_capturezone"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("func_capturezone"));
    }
    
    #endregion
    
    #region Capture Zone Geometry Tests
    
    [Fact]
    public void CTFMap_RedCaptureZoneWithoutGeometry_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Replace red zone with one that has no geometry
        var redZone = map.Entities.OfType<FuncCapturezone>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redZone);
        map.Entities.Add(new FuncCapturezone { TeamNum = Team.Red }); // No geometry
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    [Fact]
    public void CTFMap_BlueCaptureZoneWithoutGeometry_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Replace blue zone with one that has no geometry
        var blueZone = map.Entities.OfType<FuncCapturezone>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueZone);
        map.Entities.Add(new FuncCapturezone { TeamNum = Team.Blue }); // No geometry
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    [Fact]
    public void CTFMap_BothCaptureZonesWithoutGeometry_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        // Replace both zones with ones that have no geometry
        map.Entities.RemoveAll(e => e is FuncCapturezone);
        map.Entities.Add(new FuncCapturezone { TeamNum = Team.Red });
        map.Entities.Add(new FuncCapturezone { TeamNum = Team.Blue });
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("no brush geometry"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("no brush geometry"));
    }
    
    #endregion
    
    #region Spawn Height Warning Tests
    
    [Fact]
    public void CTFMap_SpawnTooLow_IncludesWarning()
    {
        var map = CreateValidCTFMap();
        
        // Replace red spawn with one that's too low (Z = 0)
        var redSpawn = map.Entities.OfType<InfoPlayerTeamspawn>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redSpawn);
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 0), Team.Red)); // Too low!
        
        var isValid = map.TryValidate(out var errors);
        
        // Warnings don't make the map invalid, but they should be reported
        Assert.True(isValid); // Still valid (warnings don't prevent building)
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("too low"));
    }
    
    [Fact]
    public void CTFMap_SpawnAtExactly8Units_IsValid()
    {
        var map = CreateValidCTFMap();
        
        // Replace spawns with ones at exactly 8 units
        map.Entities.RemoveAll(e => e is InfoPlayerTeamspawn);
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 8), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(100, 0, 8), Team.Blue));
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Empty(errors); // No warnings either
    }
    
    [Fact]
    public void CTFMap_SpawnAt7Units_IncludesWarning()
    {
        var map = CreateValidCTFMap();
        
        // Replace red spawn with one at 7 units (just below threshold)
        var redSpawn = map.Entities.OfType<InfoPlayerTeamspawn>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redSpawn);
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 7), Team.Red));
        
        var isValid = map.TryValidate(out var errors);
        
        // Warnings don't make the map invalid, but they should be reported
        Assert.True(isValid); // Still valid (warnings don't prevent building)
        Assert.Contains(errors, e => e.Contains("Warning") && e.Contains("7"));
    }
    
    #endregion
    
    #region Empty Map Tests
    
    [Fact]
    public void CTFMap_EmptyMap_ReportsAllMissingRequirements()
    {
        var map = new CTFMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        // Should have at least 6 errors: 2 spawns, 2 flags, 2 capture zones
        Assert.True(errors.Count >= 6, $"Expected at least 6 errors but got {errors.Count}: {string.Join(", ", errors)}");
    }
    
    [Fact]
    public void CTFMap_EmptyMap_ErrorCountInExceptionMessage()
    {
        var map = new CTFMap();
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        
        // Exception message should include error count
        Assert.Contains("error(s)", ex.Message);
    }
    
    #endregion
    
    #region TryValidate Tests
    
    [Fact]
    public void TryValidate_ValidMap_ReturnsEmptyErrorList()
    {
        var map = CreateValidCTFMap();
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.NotNull(errors);
        Assert.Empty(errors);
    }
    
    [Fact]
    public void TryValidate_InvalidMap_DoesNotThrow()
    {
        var map = new CTFMap(); // Empty, invalid
        
        var exception = Record.Exception(() => map.TryValidate(out _));
        
        Assert.Null(exception);
    }
    
    [Fact]
    public void TryValidate_ReturnsSpecificErrorMessages()
    {
        var map = new CTFMap();
        // Only add red spawn to get specific errors
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 16), Team.Red));
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        // Should contain blue spawn error but NOT red spawn error
        Assert.DoesNotContain(errors, e => e.Contains("Red team") && e.Contains("info_player_teamspawn"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("info_player_teamspawn"));
    }
    
    #endregion
    
    #region Edge Cases
    
    [Fact]
    public void CTFMap_MultipleSpawnsPerTeam_IsValid()
    {
        var map = CreateValidCTFMap();
        
        // Add extra spawns
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(50, 0, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(50, 50, 16), Team.Red));
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(150, 0, 16), Team.Blue));
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.True(isValid);
        Assert.Empty(errors);
    }
    
    [Fact]
    public void CTFMap_NegativeSpawnZ_IncludesWarning()
    {
        var map = CreateValidCTFMap();
        
        // Add spawn below ground
        map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 50, -10), Team.Red));
        
        var isValid = map.TryValidate(out var errors);
        
        // Warnings don't make the map invalid, but they should be reported
        Assert.True(isValid); // Still valid (warnings don't prevent building)
        Assert.Contains(errors, e => e.Contains("-10"));
    }
    
    #endregion
    
    #region Spawn Room Tests
    
    [Fact]
    public void CTFMap_MissingRedRespawnroom_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        var redRoom = map.Entities.OfType<FuncRespawnroom>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redRoom);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("func_respawnroom", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBlueRespawnroom_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        var blueRoom = map.Entities.OfType<FuncRespawnroom>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueRoom);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("func_respawnroom", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBothRespawnrooms_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        map.Entities.RemoveAll(e => e is FuncRespawnroom);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("func_respawnroom"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("func_respawnroom"));
    }
    
    [Fact]
    public void CTFMap_RespawnroomWithoutGeometry_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Replace red room with one that has no geometry
        var redRoom = map.Entities.OfType<FuncRespawnroom>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redRoom);
        map.Entities.Add(new FuncRespawnroom { TeamNum = Team.Red }); // No geometry
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    #endregion
    
    #region Regenerate Zone Tests
    
    [Fact]
    public void CTFMap_MissingRedRegenerate_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        var redRegen = map.Entities.OfType<FuncRegenerate>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redRegen);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("func_regenerate", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBlueRegenerate_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        var blueRegen = map.Entities.OfType<FuncRegenerate>().First(e => e.TeamNum == Team.Blue);
        map.Entities.Remove(blueRegen);
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Blue team", ex.Message);
        Assert.Contains("func_regenerate", ex.Message);
    }
    
    [Fact]
    public void CTFMap_MissingBothRegenerates_ReportsBothErrors()
    {
        var map = CreateValidCTFMap();
        
        map.Entities.RemoveAll(e => e is FuncRegenerate);
        
        var isValid = map.TryValidate(out var errors);
        
        Assert.False(isValid);
        Assert.Contains(errors, e => e.Contains("Red team") && e.Contains("func_regenerate"));
        Assert.Contains(errors, e => e.Contains("Blue team") && e.Contains("func_regenerate"));
    }
    
    [Fact]
    public void CTFMap_RegenerateWithoutGeometry_ThrowsValidationError()
    {
        var map = CreateValidCTFMap();
        
        // Replace red regen with one that has no geometry
        var redRegen = map.Entities.OfType<FuncRegenerate>().First(e => e.TeamNum == Team.Red);
        map.Entities.Remove(redRegen);
        map.Entities.Add(new FuncRegenerate { TeamNum = Team.Red }); // No geometry
        
        var ex = Assert.Throws<InvalidOperationException>(() => map.ToVmf());
        Assert.Contains("Red team", ex.Message);
        Assert.Contains("no brush geometry", ex.Message);
    }
    
    #endregion
}
