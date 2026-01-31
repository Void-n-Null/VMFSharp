using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp;

/// <summary>
/// Specifies materials for each face of a box brush.
/// </summary>
public class BoxMaterials
{
    public string Top { get; set; } = EntityBrush.Nodraw;
    public string Bottom { get; set; } = EntityBrush.Nodraw;
    public string Front { get; set; } = EntityBrush.Nodraw;  // +Y direction (before rotation)
    public string Back { get; set; } = EntityBrush.Nodraw;   // -Y direction
    public string Left { get; set; } = EntityBrush.Nodraw;   // -X direction
    public string Right { get; set; } = EntityBrush.Nodraw;  // +X direction
    
    /// <summary>UV scale for each face (default 0.25)</summary>
    public float TopScale { get; set; } = 0.25f;
    public float BottomScale { get; set; } = 0.25f;
    public float FrontScale { get; set; } = 0.25f;
    public float BackScale { get; set; } = 0.25f;
    public float LeftScale { get; set; } = 0.25f;
    public float RightScale { get; set; } = 0.25f;
    
    /// <summary>Whether to center the texture on each face (like Hammer's "Center" button)</summary>
    public bool TopCentered { get; set; } = false;
    public bool BottomCentered { get; set; } = false;
    public bool FrontCentered { get; set; } = false;
    public bool BackCentered { get; set; } = false;
    public bool LeftCentered { get; set; } = false;
    public bool RightCentered { get; set; } = false;

    /// <summary>All faces use the same material</summary>
    public static BoxMaterials All(string material) => new()
    {
        Top = material, Bottom = material,
        Front = material, Back = material,
        Left = material, Right = material
    };

    /// <summary>Front face uses one material, all others use another</summary>
    public static BoxMaterials FrontFacing(string frontMaterial, string otherMaterial = EntityBrush.Nodraw) => new()
    {
        Front = frontMaterial,
        Top = otherMaterial, Bottom = otherMaterial,
        Back = otherMaterial, Left = otherMaterial, Right = otherMaterial
    };

    /// <summary>Front and back faces use one material, sides use another</summary>
    public static BoxMaterials FrontBack(string frontBackMaterial, string sideMaterial = EntityBrush.Nodraw) => new()
    {
        Front = frontBackMaterial, Back = frontBackMaterial,
        Top = sideMaterial, Bottom = sideMaterial,
        Left = sideMaterial, Right = sideMaterial
    };
    
    /// <summary>All sides (not top/bottom) use the same material</summary>
    public static BoxMaterials Sides(string sideMaterial, string topBottomMaterial = EntityBrush.Nodraw) => new()
    {
        Front = sideMaterial, Back = sideMaterial,
        Left = sideMaterial, Right = sideMaterial,
        Top = topBottomMaterial, Bottom = topBottomMaterial
    };
}

/// <summary>
/// Helper class to create brush solids for brush-based entities (func_*, trigger_*, etc.)
/// </summary>
public static class EntityBrush
{
    /// <summary>Trigger material (invisible, non-solid)</summary>
    public const string Trigger = "tools/toolstrigger";
    
    /// <summary>Clip material (invisible, solid to players)</summary>
    public const string Clip = "tools/toolsclip";
    
    /// <summary>Nodraw material (invisible, solid)</summary>
    public const string Nodraw = "tools/toolsnodraw";
    
    /// <summary>Skip material (invisible, non-solid, skipped by VBSP)</summary>
    public const string Skip = "tools/toolsskip";
    
    /// <summary>No entry sign for spawn room visualizers</summary>
    public const string NoEntry = "signs/sign_no_entry";

    /// <summary>
    /// Creates a box-shaped BrushSolid for use in brush entities.
    /// The box is axis-aligned (not rotated).
    /// </summary>
    /// <param name="min">Minimum corner of the box</param>
    /// <param name="max">Maximum corner of the box</param>
    /// <param name="material">Material to use (defaults to tools/toolstrigger)</param>
    public static BrushSolid CreateBox(Vector3 min, Vector3 max, string material = Trigger)
    {
        var solid = new BrushSolid();

        // Top face (Z+)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, max.Y, max.Z),
            Plane2 = new Vector3(max.X, max.Y, max.Z),
            Plane3 = new Vector3(max.X, min.Y, max.Z),
            Material = material,
            UAxis = "[1 0 0 0] 0.25",
            VAxis = "[0 -1 0 0] 0.25"
        });

        // Bottom face (Z-)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, min.Y, min.Z),
            Plane2 = new Vector3(max.X, min.Y, min.Z),
            Plane3 = new Vector3(max.X, max.Y, min.Z),
            Material = material,
            UAxis = "[1 0 0 0] 0.25",
            VAxis = "[0 -1 0 0] 0.25"
        });

        // Left face (X-)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, max.Y, max.Z),
            Plane2 = new Vector3(min.X, min.Y, max.Z),
            Plane3 = new Vector3(min.X, min.Y, min.Z),
            Material = material,
            UAxis = "[0 1 0 0] 0.25",
            VAxis = "[0 0 -1 0] 0.25"
        });

        // Right face (X+)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, max.Y, min.Z),
            Plane2 = new Vector3(max.X, min.Y, min.Z),
            Plane3 = new Vector3(max.X, min.Y, max.Z),
            Material = material,
            UAxis = "[0 1 0 0] 0.25",
            VAxis = "[0 0 -1 0] 0.25"
        });

        // Front face (Y+)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, max.Y, max.Z),
            Plane2 = new Vector3(min.X, max.Y, max.Z),
            Plane3 = new Vector3(min.X, max.Y, min.Z),
            Material = material,
            UAxis = "[1 0 0 0] 0.25",
            VAxis = "[0 0 -1 0] 0.25"
        });

        // Back face (Y-)
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, min.Y, min.Z),
            Plane2 = new Vector3(min.X, min.Y, min.Z),
            Plane3 = new Vector3(min.X, min.Y, max.Z),
            Material = material,
            UAxis = "[1 0 0 0] 0.25",
            VAxis = "[0 0 -1 0] 0.25"
        });

        return solid;
    }

    /// <summary>
    /// Creates a box-shaped BrushSolid with different materials per face.
    /// </summary>
    /// <param name="min">Minimum corner of the box</param>
    /// <param name="max">Maximum corner of the box</param>
    /// <param name="materials">Materials for each face</param>
    public static BrushSolid CreateBox(Vector3 min, Vector3 max, BoxMaterials materials)
    {
        var solid = new BrushSolid();
        var center = (min + max) / 2f;

        // Helper to calculate centering offset for a face
        // This centers the texture on the face like Hammer's "Center" button
        // Assumes 256x256 texture by default (most common overlay size)
        static (float uOff, float vOff) GetCenteringOffset(Vector3 faceCenter, Vector3 uDir, Vector3 vDir, float scale, int textureSize = 256)
        {
            // Hammer's centering formula (reverse-engineered):
            // The offset is calculated in "unscaled texture space", then stored directly
            // Formula: offset = textureSize/2 - mod(dot / scale, textureSize)
            // where mod returns a value in [0, textureSize)
            float halfTex = 0.5f * textureSize;
            
            float uDot = faceCenter.X * uDir.X + faceCenter.Y * uDir.Y + faceCenter.Z * uDir.Z;
            float vDot = faceCenter.X * vDir.X + faceCenter.Y * vDir.Y + faceCenter.Z * vDir.Z;
            
            // Convert to unscaled texture space and wrap to [0, textureSize)
            float uScaled = uDot / scale;
            float vScaled = vDot / scale;
            
            // Proper modulo that always returns positive value
            float uMod = ((uScaled % textureSize) + textureSize) % textureSize;
            float vMod = ((vScaled % textureSize) + textureSize) % textureSize;
            
            float uOff = halfTex - uMod;
            float vOff = halfTex - vMod;
            
            return (uOff, vOff);
        }

        // Top face (Z+) - center at (center.X, center.Y, max.Z)
        var topCenter = new Vector3(center.X, center.Y, max.Z);
        var (topUOff, topVOff) = materials.TopCentered ? GetCenteringOffset(topCenter, Vector3.UnitX, -Vector3.UnitY, materials.TopScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, max.Y, max.Z),
            Plane2 = new Vector3(max.X, max.Y, max.Z),
            Plane3 = new Vector3(max.X, min.Y, max.Z),
            Material = materials.Top,
            UAxis = $"[1 0 0 {topUOff}] {materials.TopScale}",
            VAxis = $"[0 -1 0 {topVOff}] {materials.TopScale}"
        });

        // Bottom face (Z-) - center at (center.X, center.Y, min.Z)
        var bottomCenter = new Vector3(center.X, center.Y, min.Z);
        var (bottomUOff, bottomVOff) = materials.BottomCentered ? GetCenteringOffset(bottomCenter, Vector3.UnitX, -Vector3.UnitY, materials.BottomScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, min.Y, min.Z),
            Plane2 = new Vector3(max.X, min.Y, min.Z),
            Plane3 = new Vector3(max.X, max.Y, min.Z),
            Material = materials.Bottom,
            UAxis = $"[1 0 0 {bottomUOff}] {materials.BottomScale}",
            VAxis = $"[0 -1 0 {bottomVOff}] {materials.BottomScale}"
        });

        // Left face (X-) - center at (min.X, center.Y, center.Z)
        var leftCenter = new Vector3(min.X, center.Y, center.Z);
        var (leftUOff, leftVOff) = materials.LeftCentered ? GetCenteringOffset(leftCenter, Vector3.UnitY, -Vector3.UnitZ, materials.LeftScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(min.X, max.Y, max.Z),
            Plane2 = new Vector3(min.X, min.Y, max.Z),
            Plane3 = new Vector3(min.X, min.Y, min.Z),
            Material = materials.Left,
            UAxis = $"[0 1 0 {leftUOff}] {materials.LeftScale}",
            VAxis = $"[0 0 -1 {leftVOff}] {materials.LeftScale}"
        });

        // Right face (X+) - center at (max.X, center.Y, center.Z)
        var rightCenter = new Vector3(max.X, center.Y, center.Z);
        var (rightUOff, rightVOff) = materials.RightCentered ? GetCenteringOffset(rightCenter, Vector3.UnitY, -Vector3.UnitZ, materials.RightScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, max.Y, min.Z),
            Plane2 = new Vector3(max.X, min.Y, min.Z),
            Plane3 = new Vector3(max.X, min.Y, max.Z),
            Material = materials.Right,
            UAxis = $"[0 1 0 {rightUOff}] {materials.RightScale}",
            VAxis = $"[0 0 -1 {rightVOff}] {materials.RightScale}"
        });

        // Front face (Y+) - center at (center.X, max.Y, center.Z)
        var frontCenter = new Vector3(center.X, max.Y, center.Z);
        var (frontUOff, frontVOff) = materials.FrontCentered ? GetCenteringOffset(frontCenter, Vector3.UnitX, -Vector3.UnitZ, materials.FrontScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, max.Y, max.Z),
            Plane2 = new Vector3(min.X, max.Y, max.Z),
            Plane3 = new Vector3(min.X, max.Y, min.Z),
            Material = materials.Front,
            UAxis = $"[1 0 0 {frontUOff}] {materials.FrontScale}",
            VAxis = $"[0 0 -1 {frontVOff}] {materials.FrontScale}"
        });

        // Back face (Y-) - center at (center.X, min.Y, center.Z)
        var backCenter = new Vector3(center.X, min.Y, center.Z);
        var (backUOff, backVOff) = materials.BackCentered ? GetCenteringOffset(backCenter, Vector3.UnitX, -Vector3.UnitZ, materials.BackScale) : (0f, 0f);
        solid.Sides.Add(new BrushSide
        {
            Plane1 = new Vector3(max.X, min.Y, min.Z),
            Plane2 = new Vector3(min.X, min.Y, min.Z),
            Plane3 = new Vector3(min.X, min.Y, max.Z),
            Material = materials.Back,
            UAxis = $"[1 0 0 {backUOff}] {materials.BackScale}",
            VAxis = $"[0 0 -1 {backVOff}] {materials.BackScale}"
        });

        return solid;
    }

    /// <summary>
    /// Creates a box-shaped BrushSolid that can be rotated around the Z axis (yaw).
    /// Use this for brush entities that need to be placed at an angle.
    /// </summary>
    /// <param name="center">Center point of the box</param>
    /// <param name="width">Size in X direction (before rotation)</param>
    /// <param name="depth">Size in Y direction (before rotation)</param>
    /// <param name="height">Size in Z direction</param>
    /// <param name="yawDegrees">Rotation around Z axis in degrees</param>
    /// <param name="material">Material to use (defaults to tools/toolstrigger)</param>
    public static BrushSolid CreateRotatedBox(Vector3 center, float width, float depth, float height, float yawDegrees, string material = Trigger)
    {
        var halfW = width / 2f;
        var halfD = depth / 2f;
        var halfH = height / 2f;
        
        // 8 local vertices (before rotation)
        var localVerts = new Vector3[]
        {
            new(-halfW, -halfD, -halfH), // 0: bottom back left
            new( halfW, -halfD, -halfH), // 1: bottom back right
            new( halfW,  halfD, -halfH), // 2: bottom front right
            new(-halfW,  halfD, -halfH), // 3: bottom front left
            new(-halfW, -halfD,  halfH), // 4: top back left
            new( halfW, -halfD,  halfH), // 5: top back right
            new( halfW,  halfD,  halfH), // 6: top front right
            new(-halfW,  halfD,  halfH), // 7: top front left
        };
        
        // Rotate and translate vertices
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        
        var verts = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var v = localVerts[i];
            verts[i] = new Vector3(
                v.X * cos - v.Y * sin + center.X,
                v.X * sin + v.Y * cos + center.Y,
                v.Z + center.Z
            );
        }
        
        var solid = new BrushSolid();
        
        // Top face (Z+): 7, 6, 5, 4 -> use 7, 6, 5
        solid.Sides.Add(CreateSide(verts[7], verts[6], verts[5], material, yawDegrees));
        
        // Bottom face (Z-): 0, 1, 2, 3 -> use 0, 1, 2
        solid.Sides.Add(CreateSide(verts[0], verts[1], verts[2], material, yawDegrees));
        
        // Back face (Y-): 4, 5, 1, 0 -> use 4, 5, 1
        solid.Sides.Add(CreateSide(verts[4], verts[5], verts[1], material, yawDegrees));
        
        // Front face (Y+): 6, 7, 3, 2 -> use 6, 7, 3
        solid.Sides.Add(CreateSide(verts[6], verts[7], verts[3], material, yawDegrees));
        
        // Left face (X-): 7, 4, 0, 3 -> use 7, 4, 0
        solid.Sides.Add(CreateSide(verts[7], verts[4], verts[0], material, yawDegrees));
        
        // Right face (X+): 5, 6, 2, 1 -> use 5, 6, 2
        solid.Sides.Add(CreateSide(verts[5], verts[6], verts[2], material, yawDegrees));
        
        return solid;
    }

    /// <summary>
    /// Creates a box-shaped BrushSolid that can be rotated, with different materials per face.
    /// </summary>
    public static BrushSolid CreateRotatedBox(Vector3 center, float width, float depth, float height, float yawDegrees, BoxMaterials materials)
    {
        var halfW = width / 2f;
        var halfD = depth / 2f;
        var halfH = height / 2f;
        
        var localVerts = new Vector3[]
        {
            new(-halfW, -halfD, -halfH), // 0: bottom back left
            new( halfW, -halfD, -halfH), // 1: bottom back right
            new( halfW,  halfD, -halfH), // 2: bottom front right
            new(-halfW,  halfD, -halfH), // 3: bottom front left
            new(-halfW, -halfD,  halfH), // 4: top back left
            new( halfW, -halfD,  halfH), // 5: top back right
            new( halfW,  halfD,  halfH), // 6: top front right
            new(-halfW,  halfD,  halfH), // 7: top front left
        };
        
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        
        var verts = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var v = localVerts[i];
            verts[i] = new Vector3(
                v.X * cos - v.Y * sin + center.X,
                v.X * sin + v.Y * cos + center.Y,
                v.Z + center.Z
            );
        }
        
        var solid = new BrushSolid();
        
        // Top face (Z+)
        solid.Sides.Add(CreateSide(verts[7], verts[6], verts[5], materials.Top, yawDegrees, materials.TopScale, materials.TopCentered));
        // Bottom face (Z-)
        solid.Sides.Add(CreateSide(verts[0], verts[1], verts[2], materials.Bottom, yawDegrees, materials.BottomScale, materials.BottomCentered));
        // Back face (Y-)
        solid.Sides.Add(CreateSide(verts[4], verts[5], verts[1], materials.Back, yawDegrees, materials.BackScale, materials.BackCentered));
        // Front face (Y+)
        solid.Sides.Add(CreateSide(verts[6], verts[7], verts[3], materials.Front, yawDegrees, materials.FrontScale, materials.FrontCentered));
        // Left face (X-)
        solid.Sides.Add(CreateSide(verts[7], verts[4], verts[0], materials.Left, yawDegrees, materials.LeftScale, materials.LeftCentered));
        // Right face (X+)
        solid.Sides.Add(CreateSide(verts[5], verts[6], verts[2], materials.Right, yawDegrees, materials.RightScale, materials.RightCentered));
        
        return solid;
    }
    
    /// <summary>
    /// Creates a box from local min/max coordinates, transformed by position and rotation.
    /// Convenience method for EntityGroup.
    /// </summary>
    public static BrushSolid CreateTransformedBox(Vector3 localMin, Vector3 localMax, Vector3 position, float yawDegrees, string material = Trigger)
    {
        var center = (localMin + localMax) / 2f + position;
        var size = localMax - localMin;
        
        // If no rotation, use the faster axis-aligned method
        if (MathF.Abs(yawDegrees % 360f) < 0.01f)
        {
            var worldMin = localMin + position;
            var worldMax = localMax + position;
            return CreateBox(worldMin, worldMax, material);
        }
        
        // Rotate the center point
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        var localCenter = (localMin + localMax) / 2f;
        var rotatedCenter = new Vector3(
            localCenter.X * cos - localCenter.Y * sin + position.X,
            localCenter.X * sin + localCenter.Y * cos + position.Y,
            localCenter.Z + position.Z
        );
        
        return CreateRotatedBox(rotatedCenter, size.X, size.Y, size.Z, yawDegrees, material);
    }

    /// <summary>
    /// Creates a box from local min/max coordinates, transformed by position and rotation,
    /// with different materials per face.
    /// </summary>
    public static BrushSolid CreateTransformedBox(Vector3 localMin, Vector3 localMax, Vector3 position, float yawDegrees, BoxMaterials materials)
    {
        var size = localMax - localMin;
        
        // If no rotation, use the faster axis-aligned method
        if (MathF.Abs(yawDegrees % 360f) < 0.01f)
        {
            var worldMin = localMin + position;
            var worldMax = localMax + position;
            return CreateBox(worldMin, worldMax, materials);
        }
        
        // Rotate the center point
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        var localCenter = (localMin + localMax) / 2f;
        var rotatedCenter = new Vector3(
            localCenter.X * cos - localCenter.Y * sin + position.X,
            localCenter.X * sin + localCenter.Y * cos + position.Y,
            localCenter.Z + position.Z
        );
        
        return CreateRotatedBox(rotatedCenter, size.X, size.Y, size.Z, yawDegrees, materials);
    }
    
    private static BrushSide CreateSide(Vector3 p1, Vector3 p2, Vector3 p3, string material, float yawDegrees, float scale = 0.25f, bool centered = false)
    {
        // Calculate rotated UV axes based on yaw
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        
        // Determine which axis this face is primarily aligned with
        var normal = Vector3.Cross(p2 - p1, p3 - p1);
        normal = Vector3.Normalize(normal);
        
        // Calculate face center for centering
        // VMF plane points are 3 consecutive corners of a quad (p1, p2, p3, p4)
        // For a rectangle, the center is the midpoint of diagonal p1-p3
        var faceCenter = (p1 + p3) / 2f;
        
        // For centering: offset = textureSize/2 - mod(dot / scale, textureSize)
        // Assumes 256x256 texture (most common overlay size)
        const int textureSize = 256;
        float halfTex = 0.5f * textureSize;
        
        float uOff = 0, vOff = 0;
        string uAxis, vAxis;
        
        // Helper for Hammer-style centering: offset = textureSize/2 - mod(dot / scale, textureSize)
        static float CenterOffset(float dot, float scale, float halfTex, int texSize)
        {
            float scaled = dot / scale;
            float mod = ((scaled % texSize) + texSize) % texSize;
            return halfTex - mod;
        }
        
        if (MathF.Abs(normal.Z) > 0.9f)
        {
            // Top/bottom face - rotate UV in XY plane
            if (centered)
            {
                float uDot = faceCenter.X * cos + faceCenter.Y * sin;
                float vDot = faceCenter.X * -sin + faceCenter.Y * cos;
                uOff = CenterOffset(uDot, scale, halfTex, textureSize);
                vOff = CenterOffset(vDot, scale, halfTex, textureSize);
            }
            uAxis = $"[{cos:F4} {sin:F4} 0 {uOff}] {scale}";
            vAxis = $"[{-sin:F4} {cos:F4} 0 {vOff}] {scale}";
        }
        else if (MathF.Abs(normal.X * cos + normal.Y * sin) > 0.9f)
        {
            // Left/right face (after rotation) - UV uses rotated Y and Z
            if (centered)
            {
                float uDot = faceCenter.X * -sin + faceCenter.Y * cos;
                float vDot = -faceCenter.Z; // V axis is [0 0 -1]
                uOff = CenterOffset(uDot, scale, halfTex, textureSize);
                vOff = CenterOffset(vDot, scale, halfTex, textureSize);
            }
            uAxis = $"[{-sin:F4} {cos:F4} 0 {uOff}] {scale}";
            vAxis = $"[0 0 -1 {vOff}] {scale}";
        }
        else
        {
            // Front/back face (after rotation) - UV uses rotated X and Z
            if (centered)
            {
                float uDot = faceCenter.X * cos + faceCenter.Y * sin;
                float vDot = -faceCenter.Z; // V axis is [0 0 -1]
                uOff = CenterOffset(uDot, scale, halfTex, textureSize);
                vOff = CenterOffset(vDot, scale, halfTex, textureSize);
            }
            uAxis = $"[{cos:F4} {sin:F4} 0 {uOff}] {scale}";
            vAxis = $"[0 0 -1 {vOff}] {scale}";
        }
        
        return new BrushSide
        {
            Plane1 = p1,
            Plane2 = p2,
            Plane3 = p3,
            Material = material,
            UAxis = uAxis,
            VAxis = vAxis
        };
    }
}
