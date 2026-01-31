using System.Numerics;
using VMFSharp;

public class Solid
{
    public List<Side> Sides { get; set; } = new();

    /// <summary>
    /// Calculates the axis-aligned bounding box from all plane points.
    /// </summary>
    public AABB GetBounds()
    {
        var points = new List<Vector3>();
        foreach (var side in Sides)
        {
            points.Add(side.Plane.P1);
            points.Add(side.Plane.P2);
            points.Add(side.Plane.P3);
        }
        return AABB.FromPoints(points);
    }
}