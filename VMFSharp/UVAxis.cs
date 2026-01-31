using System.Numerics;
public struct UVAxis(Vector3 direction, float offset = 0, float scale = 0.25f)
{
    public Vector3 Direction { get; set; } = direction;
    public float Offset { get; set; } = offset;
    public float Scale { get; set; } = scale;
}