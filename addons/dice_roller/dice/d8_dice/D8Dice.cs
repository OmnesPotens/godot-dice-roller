using Godot;

/// <summary>
/// Eight-sided octahedron dice (square bipyramid)
/// </summary>
/// <remarks>
/// Mathematical background:
/// - A d8 dice is an octahedron, a square bipyramid with equilateral triangles as sides
/// - Faces are equilateral triangles of side l
/// - Vertices can be aligned with axes: (±d, 0, 0), (0, ±d, 0), (0, 0, ±d)
/// - Face normals are (±1,±1,±1)/sqrt(3)
/// - Rest height should match d6 (currently 2m)
/// - Rest height is the distance between opposing bottom and top face planes
/// - Choosing planes with all coords sharing sign: x+y+z=d and x+y+z=-d
/// - l = |d - (-d)|/sqrt(3) = 2
/// - 2d/sqrt(3) = 2
/// - d = sqrt(3)
/// </remarks>
[GlobalClass]
public partial class D8Dice : Dice
{
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d8_dice/d8_dice.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d8_dice/d8_dice.tscn");
    }
    
    public D8Dice()
    {
        sides = new()
        {
            { 4, new Vector3(1, 1, 1).Normalized() },
            { 6, new Vector3(-1, 1, 1).Normalized() },
            { 8, new Vector3(-1, 1, -1).Normalized() },
            { 2, new Vector3(1, 1, -1).Normalized() },
            { 1, new Vector3(1, -1, 1).Normalized() },
            { 7, new Vector3(-1, -1, 1).Normalized() },
            { 5, new Vector3(-1, -1, -1).Normalized() },
            { 3, new Vector3(1, -1, -1).Normalized() }
        };
        
        highlightOrientation = new();
        foreach (var kvp in sides)
        {
            highlightOrientation[kvp.Key] = kvp.Value.Y < 0.0f ? Vector3.Down : Vector3.Up;
        }
    }
}