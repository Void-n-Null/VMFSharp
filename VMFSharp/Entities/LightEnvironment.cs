using System.Numerics;
using System.Text; // For WriteProperties

namespace VMFSharp.Entities;

/// <summary>
/// Represents a light color with RGB values and intensity.
/// Used for light_environment brightness and ambient settings.
/// </summary>
public readonly struct LightColor
{
    /// <summary>Red component (0-255)</summary>
    public byte R { get; }
    
    /// <summary>Green component (0-255)</summary>
    public byte G { get; }
    
    /// <summary>Blue component (0-255)</summary>
    public byte B { get; }
    
    /// <summary>Light intensity (typically 0-1000+)</summary>
    public int Intensity { get; }

    /// <summary>
    /// Creates a light color with the specified RGB values and intensity.
    /// </summary>
    /// <param name="r">Red (0-255)</param>
    /// <param name="g">Green (0-255)</param>
    /// <param name="b">Blue (0-255)</param>
    /// <param name="intensity">Light intensity (typically 50-1000)</param>
    public LightColor(byte r, byte g, byte b, int intensity)
    {
        R = r;
        G = g;
        B = b;
        Intensity = intensity;
    }

    /// <summary>
    /// Converts to VMF format: "R G B intensity"
    /// </summary>
    public override string ToString() => $"{R} {G} {B} {Intensity}";

    /// <summary>
    /// Creates a LightColor from a VMF string "R G B intensity"
    /// </summary>
    public static LightColor Parse(string value)
    {
        var parts = value.Split(' ');
        return new LightColor(
            byte.Parse(parts[0]),
            byte.Parse(parts[1]),
            byte.Parse(parts[2]),
            int.Parse(parts[3]));
    }
}

/// <summary>
/// Global directional light that simulates sunlight/moonlight.
/// Controls both the direct sun/moon light and the ambient sky light.
/// 
/// <para>
/// The light_environment entity is required for outdoor maps. It provides:
/// <list type="bullet">
///   <item><description>Direct sunlight (controlled by Brightness, Pitch, and Angles)</description></item>
///   <item><description>Ambient sky light (controlled by Ambient)</description></item>
/// </list>
/// </para>
/// 
/// <para>
/// <b>Important:</b> The lighting values must match your skybox texture.
/// See the TF2 Sky List for correct values:
/// https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Team_Fortress_2_Sky_List
/// </para>
/// </summary>
public class LightEnvironment : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "light_environment";

    /// <summary>
    /// Direct sunlight/moonlight color and intensity.
    /// Higher intensity = brighter direct light and sharper shadows.
    /// Typical values: intensity 400-1000 for daylight.
    /// </summary>
    public LightColor Brightness { get; set; }

    /// <summary>
    /// Ambient sky light color and intensity.
    /// This fills in shadows and provides overall scene lighting.
    /// Lower values = darker shadows, higher = softer shadows.
    /// Typical values: intensity 50-500.
    /// </summary>
    public LightColor Ambient { get; set; }

    /// <summary>
    /// Sun pitch angle in degrees.
    /// <list type="bullet">
    ///   <item><description>0 = sun at horizon</description></item>
    ///   <item><description>-45 = sun 45° above horizon (typical daytime)</description></item>
    ///   <item><description>-90 = sun directly overhead (noon)</description></item>
    /// </list>
    /// </summary>
    public float Pitch { get; set; } = -45f;

    /// <summary>
    /// Sun yaw angle in degrees (compass direction).
    /// <list type="bullet">
    ///   <item><description>0 = North (+Y)</description></item>
    ///   <item><description>90 = East (+X)</description></item>
    ///   <item><description>180 = South (-Y)</description></item>
    ///   <item><description>270 = West (-X)</description></item>
    /// </list>
    /// </summary>
    public float SunYaw { get; set; } = 0f;

    /// <summary>
    /// Spread angle for soft shadows (HDR only).
    /// Higher values = softer shadow edges.
    /// Typical values: 0-15.
    /// </summary>
    public float SunSpreadAngle { get; set; } = 0f;

    /// <summary>
    /// Creates a light_environment with default settings.
    /// You should set Brightness and Ambient to match your skybox.
    /// </summary>
    public LightEnvironment()
    {
        Origin = new Vector3(0, 0, 256);
    }

    /// <summary>
    /// Creates a light_environment with the specified settings.
    /// </summary>
    /// <param name="brightness">Direct sunlight color and intensity</param>
    /// <param name="ambient">Ambient sky light color and intensity</param>
    /// <param name="pitch">Sun pitch angle (-90 to 0, negative = above horizon)</param>
    /// <param name="sunYaw">Sun direction in degrees (0-360)</param>
    public LightEnvironment(LightColor brightness, LightColor ambient, float pitch = -45f, float sunYaw = 0f)
        : this()
    {
        Brightness = brightness;
        Ambient = ambient;
        Pitch = pitch;
        SunYaw = sunYaw;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        sb.AppendLine($"{indent}\"_light\" \"{Brightness}\"");
        sb.AppendLine($"{indent}\"_ambient\" \"{Ambient}\"");
        sb.AppendLine($"{indent}\"pitch\" \"{Pitch}\"");
        sb.AppendLine($"{indent}\"angles\" \"0 {SunYaw} 0\"");
        if (SunSpreadAngle > 0)
            sb.AppendLine($"{indent}\"SunSpreadAngle\" \"{SunSpreadAngle}\"");
    }

    #region TF2 Skybox Presets

    /// <summary>
    /// Creates light_environment settings for sky_tf2_04 (used in ctf_2fort).
    /// Bright daylight with warm sun and cool ambient.
    /// </summary>
    public static LightEnvironment SkyTF2_04() => new(
        brightness: new LightColor(216, 207, 194, 700),
        ambient: new LightColor(200, 202, 230, 60),
        pitch: -45f,
        sunYaw: 145f);

    /// <summary>
    /// Creates light_environment settings for sky_dustbowl_01 (used in cp_dustbowl).
    /// Desert/dusty daylight.
    /// </summary>
    public static LightEnvironment SkyDustbowl_01() => new(
        brightness: new LightColor(254, 210, 152, 800),
        ambient: new LightColor(151, 135, 180, 420),
        pitch: -25f,
        sunYaw: 30f);

    /// <summary>
    /// Creates light_environment settings for sky_goldrush_01 (used in pl_goldrush).
    /// Warm desert sun.
    /// </summary>
    public static LightEnvironment SkyGoldrush_01() => new(
        brightness: new LightColor(254, 226, 186, 600),
        ambient: new LightColor(118, 114, 139, 350),
        pitch: -35f,
        sunYaw: 108f);

    /// <summary>
    /// Creates light_environment settings for sky_hydro_01 (pl_badwater variant).
    /// Warm desert/industrial lighting with neutral shadows.
    /// </summary>
    public static LightEnvironment SkyHydro_01() => new(
        brightness: new LightColor(254, 226, 186, 700),
        ambient: new LightColor(118, 114, 139, 350),
        pitch: -35f,
        sunYaw: 38f);

    /// <summary>
    /// Creates light_environment settings for sky_hydro_01 (tc_hydro variant).
    /// Overcast lighting with blue-tinted ambient.
    /// </summary>
    public static LightEnvironment SkyHydro_01_TcHydro() => new(
        brightness: new LightColor(244, 215, 193, 750),
        ambient: new LightColor(156, 178, 255, 250),
        pitch: -37f,
        sunYaw: 51f);

    /// <summary>
    /// Creates light_environment settings for sky_upward (used in pl_upward).
    /// Bright alpine daylight.
    /// </summary>
    public static LightEnvironment SkyUpward() => new(
        brightness: new LightColor(253, 242, 208, 1000),
        ambient: new LightColor(159, 174, 185, 450),
        pitch: -55f,
        sunYaw: 325f);

    /// <summary>
    /// Creates light_environment settings for sky_night_01 (used in plr_pipeline).
    /// Nighttime lighting with moonlight.
    /// </summary>
    public static LightEnvironment SkyNight_01() => new(
        brightness: new LightColor(34, 38, 45, 250),
        ambient: new LightColor(26, 29, 34, 250),
        pitch: -35f,
        sunYaw: 265f);

    /// <summary>
    /// Creates light_environment settings for sky_halloween (used in cp_manor_event).
    /// Spooky Halloween lighting.
    /// </summary>
    public static LightEnvironment SkyHalloween() => new(
        brightness: new LightColor(149, 164, 181, 190),
        ambient: new LightColor(79, 94, 128, 90),
        pitch: -30f,
        sunYaw: 105f);

    /// <summary>
    /// Creates light_environment settings for sky_trainyard_01 (used in cp_gorge, arena_lumberyard).
    /// Clear sky daylight.
    /// </summary>
    public static LightEnvironment SkyTrainyard_01() => new(
        brightness: new LightColor(253, 243, 208, 600),
        ambient: new LightColor(124, 138, 203, 500),
        pitch: -65f,
        sunYaw: 300f);

    /// <summary>
    /// Creates light_environment settings for sky_well_01 (used in cp_well, ctf_well).
    /// Industrial/evening lighting.
    /// </summary>
    public static LightEnvironment SkyWell_01() => new(
        brightness: new LightColor(248, 197, 139, 400),
        ambient: new LightColor(142, 154, 182, 200),
        pitch: -35f,
        sunYaw: 300f);

    /// <summary>
    /// Creates light_environment settings for sky_granary_01 (used in cp_granary).
    /// Warm daylight.
    /// </summary>
    public static LightEnvironment SkyGranary_01() => new(
        brightness: new LightColor(255, 226, 196, 500),
        ambient: new LightColor(116, 113, 149, 300),
        pitch: -15f,
        sunYaw: 130f);

    /// <summary>
    /// Creates light_environment settings for sky_badlands_01 (used in cp_badlands).
    /// Desert badlands lighting.
    /// </summary>
    public static LightEnvironment SkyBadlands_01() => new(
        brightness: new LightColor(251, 201, 155, 250),
        ambient: new LightColor(153, 159, 187, 170),
        pitch: -30f,
        sunYaw: 210f);

    #endregion
}
