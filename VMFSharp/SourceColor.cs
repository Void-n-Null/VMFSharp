namespace VMFSharp;

/// <summary>
/// Represents a Source engine color value (RGB with optional brightness).
/// Used for light colors, render colors, etc.
/// </summary>
public readonly struct SourceColor
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }
    
    /// <summary>Brightness value (for lights) or alpha. Null for 3-component colors.</summary>
    public int? Brightness { get; init; }

    public SourceColor(byte r, byte g, byte b, int? brightness = null)
    {
        R = r; G = g; B = b; Brightness = brightness;
    }

    /// <summary>Parse from FGD default format: "R G B" or "R G B Brightness"</summary>
    public static SourceColor Parse(string value)
    {
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3) return White();
        
        var r = byte.TryParse(parts[0], out var rv) ? rv : (byte)255;
        var g = byte.TryParse(parts[1], out var gv) ? gv : (byte)255;
        var b = byte.TryParse(parts[2], out var bv) ? bv : (byte)255;
        int? brightness = parts.Length >= 4 && int.TryParse(parts[3], out var br) ? br : null;
        
        return new SourceColor(r, g, b, brightness);
    }

    /// <summary>Convert to VMF format string</summary>
    public string ToVmfString() => Brightness.HasValue 
        ? $"{R} {G} {B} {Brightness}" 
        : $"{R} {G} {B}";

    public override string ToString() => ToVmfString();

    // Common presets
    public static SourceColor White(int brightness = 200) => new(255, 255, 255, brightness);
    public static SourceColor Black => new(0, 0, 0);
    public static SourceColor Red(int brightness = 200) => new(255, 0, 0, brightness);
    public static SourceColor Green(int brightness = 200) => new(0, 255, 0, brightness);
    public static SourceColor Blue(int brightness = 200) => new(0, 0, 255, brightness);
    public static SourceColor Orange(int brightness = 200) => new(255, 128, 0, brightness);
    public static SourceColor Yellow(int brightness = 200) => new(255, 255, 0, brightness);
    public static SourceColor Cyan(int brightness = 200) => new(0, 255, 255, brightness);
    public static SourceColor Magenta(int brightness = 200) => new(255, 0, 255, brightness);
    
    /// <summary>HDR default: use base color values with specified scale</summary>
    public static SourceColor HdrDefault(int scale = 1) => new(255, 255, 255, scale);
    
    /// <summary>Check if this represents an HDR "use default" value (-1 -1 -1)</summary>
    public bool IsHdrDefault => R == 255 && G == 255 && B == 255 && Brightness == -1;
    
    /// <summary>Create a color without brightness (for rendercolor, etc.)</summary>
    public static SourceColor Rgb(byte r, byte g, byte b) => new(r, g, b, null);
}
