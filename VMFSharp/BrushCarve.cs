using System.Numerics;

namespace VMFSharp;

/// <summary>
/// Provides CSG (Constructive Solid Geometry) subtraction operations for brushes.
/// Used to carve holes in geometry for windows, doors, etc.
/// </summary>
public static class BrushCarve
{
    /// <summary>
    /// Result of a carve operation on a single solid.
    /// </summary>
    public readonly struct SubtractResult
    {
        /// <summary>The original solid that was carved.</summary>
        public Solid Original { get; init; }
        
        /// <summary>The material of the original solid (from first side).</summary>
        public string Material { get; init; }
        
        /// <summary>The remaining pieces after subtracting the cutter. Empty if fully consumed.</summary>
        public IReadOnlyList<Solid> Remaining { get; init; }
        
        /// <summary>The actual intersection volume (where the cut happened). Null if no intersection.</summary>
        public AABB? Intersection { get; init; }
        
        /// <summary>True if the original was completely consumed by the cutter.</summary>
        public bool FullyConsumed => Remaining.Count == 0;
    }

    /// <summary>
    /// Subtracts a cutter volume from a single solid, returning the remaining pieces.
    /// For axis-aligned boxes, produces up to 6 remaining pieces forming a frame around the cut.
    /// </summary>
    /// <param name="subject">The solid to carve.</param>
    /// <param name="cutter">The volume to subtract.</param>
    /// <returns>Subtraction result with remaining pieces.</returns>
    public static SubtractResult Subtract(Solid subject, AABB cutter)
    {
        var subjectBounds = subject.GetBounds();
        var material = subject.Sides.Count > 0 ? subject.Sides[0].Material : "DEV/DEV_MEASUREGENERIC01";
        
        // No intersection - return original unchanged
        if (!subjectBounds.Overlaps(cutter))
        {
            return new SubtractResult
            {
                Original = subject,
                Material = material,
                Remaining = new[] { subject },
                Intersection = null
            };
        }
        
        // Compute the actual intersection volume
        var intersection = subjectBounds.Intersection(cutter);
        if (intersection is null)
        {
            return new SubtractResult
            {
                Original = subject,
                Material = material,
                Remaining = new[] { subject },
                Intersection = null
            };
        }
        
        var iBox = intersection.Value;
        var sMin = subjectBounds.Min;
        var sMax = subjectBounds.Max;
        var iMin = iBox.Min;
        var iMax = iBox.Max;
        
        var remaining = new List<Solid>();
        
        // Slice into up to 6 pieces around the intersection
        // The order matters - we progressively constrain the bounds
        
        // 1. Left piece (X-): full Y and Z extent
        if (sMin.X < iMin.X)
        {
            var box = CreateBox(
                new Vector3(sMin.X, sMin.Y, sMin.Z),
                new Vector3(iMin.X, sMax.Y, sMax.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        // 2. Right piece (X+): full Y and Z extent
        if (iMax.X < sMax.X)
        {
            var box = CreateBox(
                new Vector3(iMax.X, sMin.Y, sMin.Z),
                new Vector3(sMax.X, sMax.Y, sMax.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        // 3. Bottom piece (Y-): clamped X, full Z
        if (sMin.Y < iMin.Y)
        {
            var box = CreateBox(
                new Vector3(iMin.X, sMin.Y, sMin.Z),
                new Vector3(iMax.X, iMin.Y, sMax.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        // 4. Top piece (Y+): clamped X, full Z
        if (iMax.Y < sMax.Y)
        {
            var box = CreateBox(
                new Vector3(iMin.X, iMax.Y, sMin.Z),
                new Vector3(iMax.X, sMax.Y, sMax.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        // 5. Front piece (Z-): clamped X and Y
        if (sMin.Z < iMin.Z)
        {
            var box = CreateBox(
                new Vector3(iMin.X, iMin.Y, sMin.Z),
                new Vector3(iMax.X, iMax.Y, iMin.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        // 6. Back piece (Z+): clamped X and Y
        if (iMax.Z < sMax.Z)
        {
            var box = CreateBox(
                new Vector3(iMin.X, iMin.Y, iMax.Z),
                new Vector3(iMax.X, iMax.Y, sMax.Z),
                material);
            if (box != null) remaining.Add(box);
        }
        
        return new SubtractResult
        {
            Original = subject,
            Material = material,
            Remaining = remaining,
            Intersection = intersection
        };
    }

    /// <summary>
    /// Subtracts a cutter volume from multiple solids.
    /// </summary>
    /// <param name="solids">All solids to potentially carve.</param>
    /// <param name="cutter">The volume to subtract.</param>
    /// <returns>Results for each solid that was affected (intersected the cutter).</returns>
    public static IReadOnlyList<SubtractResult> SubtractFromAll(IEnumerable<Solid> solids, AABB cutter)
    {
        var results = new List<SubtractResult>();
        
        foreach (var solid in solids)
        {
            var bounds = solid.GetBounds();
            if (bounds.Overlaps(cutter))
            {
                results.Add(Subtract(solid, cutter));
            }
        }
        
        return results;
    }

    /// <summary>
    /// Creates a fill brush for the carved space (e.g., glass for a window).
    /// </summary>
    /// <param name="bounds">The carved volume to fill.</param>
    /// <param name="material">Material for the fill brush.</param>
    /// <returns>A solid brush filling the carved space.</returns>
    public static Solid CreateFill(AABB bounds, string material)
    {
        var brush = Brush.CreateBox(bounds.Min, bounds.Max, material);
        return brush.Solid;
    }

    /// <summary>
    /// Creates a box solid, returning null if the box has no volume.
    /// </summary>
    private static Solid? CreateBox(Vector3 min, Vector3 max, string material)
    {
        // Ensure the box has positive volume
        if (max.X <= min.X || max.Y <= min.Y || max.Z <= min.Z)
            return null;
        
        return Brush.CreateBox(min, max, material).Solid;
    }
}
