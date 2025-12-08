using Godot;
using System;

/// <summary>
/// Twenty-sided icosahedron dice
/// An icosahedron is formed by equilateral triangles.
/// See the mathematical derivations in the comments below.
/// </summary>
/// <remarks>
/// Mathematical background:
/// - Height of equilateral triangle: h = l * sqrt(3)/2
/// - Bisecting an icosahedron creates an irregular hexagon
/// - Normals are calculated using spherical coordinates
/// - e1 = asin(cos(pi/5) / (sin(pi/5) * sqrt(3)))
/// - e2 = asin((1-cos(pi/5)) / 2 / sin(pi/5) / cos(pi/6))
/// 
/// Relative size: d6 is 14mm, d20 is 22mm (ratio: 1.571428571428571)
/// Source: https://www.dice.co.uk/outlines.htm
/// </remarks>
[GlobalClass]
public partial class D20Dice : Dice
{
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d20_dice/d20_dice.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d20_dice/d20_dice.tscn");
    }
    
    private Vector3 Spherical(float azimuth, float elevation)
    {
        return new Vector3(
            Mathf.Cos(elevation) * Mathf.Cos(azimuth),
            Mathf.Sin(elevation),
            Mathf.Cos(elevation) * Mathf.Sin(azimuth)
        );
    }
    
    private Vector3 CapFaceNormal(int count)
    {
        // e1 = asin(cos(pi/5) / (sin(pi/5) * sqrt(3)))
        float elevation = Mathf.Asin(Mathf.Cos(Mathf.Pi / 5) / (Mathf.Sqrt(3) * Mathf.Sin(Mathf.Pi / 5)));
        float azimuth = 2 * count * Mathf.Pi / 5 + Mathf.Pi;
        return Spherical(azimuth, elevation);
    }
    
    private Vector3 MidFaceNormal(int count)
    {
        // e2 = asin((1-cos(pi/5)) / 2 / sin(pi/5) / cos(pi/6))
        float elevation = Mathf.Asin((1.0f - Mathf.Cos(Mathf.Pi / 5)) / 2.0f / Mathf.Sin(Mathf.Pi / 5) / Mathf.Cos(Mathf.Pi / 6));
        float azimuth = 2 * count * Mathf.Pi / 5 + Mathf.Pi;
        return Spherical(azimuth, elevation);
    }
    
    public D20Dice()
    {
        sides = new()
        {
            { 13, CapFaceNormal(-2) },
            { 20, CapFaceNormal(-1) },
            { 12, CapFaceNormal(0) },
            { 19, CapFaceNormal(1) },
            { 6, CapFaceNormal(2) },
            { 11, MidFaceNormal(-2) },
            { 5, MidFaceNormal(-1) },
            { 9, MidFaceNormal(0) },
            { 3, MidFaceNormal(1) },
            { 17, MidFaceNormal(2) },
            { 14, -CapFaceNormal(-2) },
            { 1, -CapFaceNormal(-1) },
            { 8, -CapFaceNormal(0) },
            { 15, -CapFaceNormal(1) },
            { 7, -CapFaceNormal(2) },
            { 16, -MidFaceNormal(-2) },
            { 10, -MidFaceNormal(-1) },
            { 4, -MidFaceNormal(0) },
            { 18, -MidFaceNormal(1) },
            { 2, -MidFaceNormal(2) }
        };
        
        highlightOrientation = new()
        {
            { 13, Vector3.Up },
            { 20, Vector3.Up },
            { 12, Vector3.Up },
            { 19, Vector3.Up },
            { 6, Vector3.Up },
            { 7, -Vector3.Up },
            { 15, -Vector3.Up },
            { 1, -Vector3.Up },
            { 8, -Vector3.Up },
            { 14, -Vector3.Up },
            { 11, Vector3.Down },
            { 5, Vector3.Down },
            { 9, Vector3.Down },
            { 3, Vector3.Down },
            { 17, Vector3.Down },
            { 2, -Vector3.Down },
            { 18, -Vector3.Down },
            { 10, -Vector3.Down },
            { 4, -Vector3.Down },
            { 16, -Vector3.Down }
        };
    }
}