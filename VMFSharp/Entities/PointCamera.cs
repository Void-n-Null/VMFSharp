// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Camera
/// </summary>
public partial class PointCamera : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "point_camera";

    /// <summary>
    /// Field of view in degrees
    /// </summary>
    public float FOV { get; set; } = 90f;

    /// <summary>
    /// Screen Aspect Ratio
    /// </summary>
    public CtfOvertime UseScreenAspectRatio { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Fog Enable
    /// </summary>
    public CtfOvertime FogEnable { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Fog Color
    /// </summary>
    public string? FogColor { get; set; } = "0 0 0";

    /// <summary>
    /// The near fog plane.
    /// </summary>
    public float FogStart { get; set; } = 2048f;

    /// <summary>
    /// The far fog/clipping plane.
    /// </summary>
    public float FogEnd { get; set; } = 4096f;

    /// <summary>
    /// The maximum fog density. 0=no fog, 1=full fog.
    /// </summary>
    public float FogMaxDensity { get; set; } = 1f;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Start Off</summary>
    public bool StartOff
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new PointCamera</summary>
    public PointCamera() { }

    /// <summary>Creates a new PointCamera at the specified position</summary>
    public PointCamera(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "FOV", FOV, 90f);
        WriteProperty(sb, indent, "UseScreenAspectRatio", UseScreenAspectRatio, CtfOvertime.No);
        WriteProperty(sb, indent, "fogEnable", FogEnable, CtfOvertime.No);
        WriteProperty(sb, indent, "fogColor", FogColor);
        WriteProperty(sb, indent, "fogStart", FogStart, 2048f);
        WriteProperty(sb, indent, "fogEnd", FogEnd, 4096f);
        WriteProperty(sb, indent, "fogMaxDensity", FogMaxDensity, 1f);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
