using Godot;

/// <summary>
/// Standard six-sided cube dice
/// </summary>
[GlobalClass]
public partial class D6Dice : Dice
{
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d6_dice/d6_dice.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d6_dice/d6_dice.tscn");
    }
    
    public D6Dice()
    {
        sides = new()
        {
            { 1, Vector3.Left },
            { 2, Vector3.Forward },
            { 3, Vector3.Down },
            { 4, Vector3.Up },
            { 5, Vector3.Back },
            { 6, Vector3.Right }
        };
        
        highlightOrientation = new()
        {
            { 1, Vector3.Up },
            { 2, Vector3.Left },
            { 3, Vector3.Forward },
            { 4, Vector3.Right },
            { 5, Vector3.Down },
            { 6, Vector3.Back }
        };
    }
}