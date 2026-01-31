using System.Numerics;

public struct Plane(Vector3 p1, Vector3 p2, Vector3 p3)
{
    public Vector3 P1 { get; set; } = p1;
    public Vector3 P2 { get; set; } = p2;
    public Vector3 P3 { get; set; } = p3;
}