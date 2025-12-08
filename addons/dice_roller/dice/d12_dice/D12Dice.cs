
using Godot;
using System;

/// <summary>
/// Twelve-sided dodecahedron dice
/// </summary>
[GlobalClass]
public partial class D12Dice : Dice
{
    private static float Cose = 2.0f / Mathf.Sqrt(5.0f);
    private static float Sine = 1.0f / Mathf.Sqrt(5.0f);
    
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d12_dice/d12-icon.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d12_dice/d12_dice.tscn");
    }
    
    private Vector3 FaceOrientation(int sector)
    {
        if (sector == 0)
            return Vector3.Up;
            
        float azimuth = sector * Mathf.Tau / 5.0f;
        return new Vector3(
            Cose * Mathf.Sin(azimuth),
            Sine,
            Cose * Mathf.Cos(azimuth)
        );
    }
    
    public D12Dice()
    {
        sides = new()
        {
            { 1, FaceOrientation(0) },
            { 3, FaceOrientation(1) },
            { 11, FaceOrientation(2) },
            { 9, FaceOrientation(3) },
            { 7, FaceOrientation(4) },
            { 5, FaceOrientation(5) },
            { 12, -FaceOrientation(0) },
            { 10, -FaceOrientation(1) },
            { 2, -FaceOrientation(2) },
            { 4, -FaceOrientation(3) },
            { 6, -FaceOrientation(4) },
            { 8, -FaceOrientation(5) }
        };
        
        highlightOrientation = new();
        foreach (var kvp in sides)
        {
            highlightOrientation[kvp.Key] = Vector3.Up * Mathf.Sign(kvp.Value.Y);
        }
        highlightOrientation[1] = Vector3.Back;
        highlightOrientation[12] = Vector3.Forward;
    }
}