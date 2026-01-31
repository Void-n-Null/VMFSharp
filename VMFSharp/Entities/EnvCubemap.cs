// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that creates a sample point for the Cubic Environment Map.
/// </summary>
public partial class EnvCubemap : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "env_cubemap";

    /// <summary>
    /// Cubemap Size
    /// </summary>
    public Cubemapsize Cubemapsize { get; set; } = Cubemapsize.Default;

    /// <summary>
    /// (Optional) Brushes faces to directly attach to the env_cubemap. Press Pick then click on faces in the 3D View to select them. Use CTRL while clicking to add or remove from the selection.
    /// </summary>
    public string? Sides { get; set; }

    /// <summary>Creates a new EnvCubemap</summary>
    public EnvCubemap() { }

    /// <summary>Creates a new EnvCubemap at the specified position</summary>
    public EnvCubemap(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "cubemapsize", Cubemapsize, Cubemapsize.Default);
        WriteProperty(sb, indent, "sides", Sides);
    }
}
