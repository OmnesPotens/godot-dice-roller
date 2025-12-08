using Godot;
using System;

/// <summary>
/// Percentile dice (00-90)
/// </summary>
[GlobalClass]
public partial class D10x10Dice : D10Dice
{
    public new static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d10x10_dice/d10x10_dice.svg");
    }
    
    public new static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d10x10_dice/d10x10_dice.tscn");
    }
    
    protected override void GenerateFaces()
    {
        sides = new()
        {
            { 50, FaceOrientation(2) },
            { 30, FaceOrientation(1) },
            { 70, FaceOrientation(0) },
            { 10, FaceOrientation(-1) },
            { 90, FaceOrientation(-2) },
            { 40, -FaceOrientation(2) },
            { 60, -FaceOrientation(1) },
            { 20, -FaceOrientation(0) },
            { 80, -FaceOrientation(-1) },
            { 0, -FaceOrientation(-2) }
        };
    }
}