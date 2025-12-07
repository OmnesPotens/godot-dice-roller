using Godot;

/// <summary>
/// Resource defining a dice configuration
/// </summary>
[GlobalClass]
public partial class DiceDef : Resource
{
    [Export]
    public string Name { get; set; } = "Dice";
    
    [Export]
    public Color Color { get; set; } = Colors.AntiqueWhite;
    
    [Export]
    public DiceShape Shape
    {
        get => _shape;
        set => _shape = value;
    }
    private DiceShape _shape = new DiceShape("D6");
    
    // Legacy support for sides attribute
    [Export(PropertyHint.None, "")]
    public int Sides
    {
        get => _sides;
        set
        {
            if (value != 0)
            {
                GD.PushWarning($"Migrating legacy DiceDef named {Name}: sides attribute was {value}");
                Shape = DiceShape.FromSides(value);
                _sides = 0; // Mark as migrated
            }
        }
    }
    private int _sides = 0;
    
    public DiceDef()
    {
        if (_sides != 0)
        {
            Sides = _sides; // Force migration
        }
    }
    
    public override string ToString()
    {
        return $"DiceDef('{Name}' {Shape} {Color})";
    }
}