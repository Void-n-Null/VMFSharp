using System.Numerics;

namespace VMFSharp;

/// <summary>
/// Axis-Aligned Bounding Box for spatial queries and CSG operations.
/// </summary>
public readonly struct AABB
{
    public Vector3 Min { get; }
    public Vector3 Max { get; }

    public AABB(Vector3 min, Vector3 max)
    {
        // Ensure min <= max on all axes
        Min = Vector3.Min(min, max);
        Max = Vector3.Max(min, max);
    }

    public Vector3 Size => Max - Min;
    public Vector3 Center => (Min + Max) / 2f;

    /// <summary>
    /// Returns true if this AABB intersects another (overlapping or touching).
    /// </summary>
    public bool Intersects(AABB other)
    {
        return Min.X <= other.Max.X && Max.X >= other.Min.X &&
               Min.Y <= other.Max.Y && Max.Y >= other.Min.Y &&
               Min.Z <= other.Max.Z && Max.Z >= other.Min.Z;
    }

    /// <summary>
    /// Returns true if this AABB strictly overlaps another (not just touching).
    /// </summary>
    public bool Overlaps(AABB other)
    {
        return Min.X < other.Max.X && Max.X > other.Min.X &&
               Min.Y < other.Max.Y && Max.Y > other.Min.Y &&
               Min.Z < other.Max.Z && Max.Z > other.Min.Z;
    }

    /// <summary>
    /// Returns true if this AABB fully contains another.
    /// </summary>
    public bool Contains(AABB other)
    {
        return Min.X <= other.Min.X && Max.X >= other.Max.X &&
               Min.Y <= other.Min.Y && Max.Y >= other.Max.Y &&
               Min.Z <= other.Min.Z && Max.Z >= other.Max.Z;
    }

    /// <summary>
    /// Returns the intersection of two AABBs, or null if they don't overlap.
    /// </summary>
    public AABB? Intersection(AABB other)
    {
        if (!Overlaps(other))
            return null;

        return new AABB(
            Vector3.Max(Min, other.Min),
            Vector3.Min(Max, other.Max)
        );
    }

    /// <summary>
    /// Returns true if this AABB has positive volume.
    /// </summary>
    public bool IsValid => Min.X < Max.X && Min.Y < Max.Y && Min.Z < Max.Z;

    /// <summary>
    /// Expands this AABB to include a point.
    /// </summary>
    public AABB ExpandToInclude(Vector3 point)
    {
        return new AABB(
            Vector3.Min(Min, point),
            Vector3.Max(Max, point)
        );
    }

    /// <summary>
    /// Creates an AABB from a collection of points.
    /// </summary>
    public static AABB FromPoints(IEnumerable<Vector3> points)
    {
        var min = new Vector3(float.MaxValue);
        var max = new Vector3(float.MinValue);

        foreach (var p in points)
        {
            min = Vector3.Min(min, p);
            max = Vector3.Max(max, p);
        }

        return new AABB(min, max);
    }

    public override string ToString() => $"AABB({Min} -> {Max})";
}
