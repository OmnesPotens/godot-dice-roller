using Godot;
using Godot.Collections;

/// <summary>
/// A Control holding an actionable Dice Roller in a SubViewport
/// </summary>
[Tool]
public partial class DiceRollerControl : SubViewportContainer
{
    private static readonly PackedScene DiceRollerScene = GD.Load<PackedScene>("res://addons/dice_roller/dice_roller/dice_roller.tscn");
    
    [Export]
    public Array<DiceDef> DiceSet
    {
        get => _diceSet;
        set
        {
            if (roller == null)
            {
                _diceSet = value;
                return;
            }
            roller.DiceSet = value;
            _diceSet = roller.DiceSet;
        }
    }
    private Array<DiceDef> _diceSet = new();
    
    [Export]
    public Color RollerColor
    {
        get => _rollerColor;
        set
        {
            _rollerColor = value;
            if (roller != null)
                roller.RollerColor = value;
        }
    }
    private Color _rollerColor = Colors.DarkGreen;
    
    [Export]
    public Vector3 RollerSize
    {
        get => _rollerSize;
        set
        {
            _rollerSize = value;
            if (roller != null)
                roller.RollerSize = value;
        }
    }
    private Vector3 _rollerSize = new Vector3(9, 12, 5);
    
    [Export]
    public bool Interactive
    {
        get => _interactive;
        set
        {
            _interactive = value;
            if (roller != null)
                roller.Interactive = value;
        }
    }
    private bool _interactive = true;
    
    [Signal]
    public delegate void RollStartedEventHandler();
    
    [Signal]
    public delegate void RollFinnishedEventHandler(int value);
    
    private DiceRoller roller;
    private SubViewport viewport;
    
    public DiceRollerControl()
    {
        Stretch = true;
    }
    
    public override void _Ready()
    {
        viewport = new SubViewport();
        AddChild(viewport);
        
        roller = DiceRollerScene.Instantiate<DiceRoller>();
        viewport.AddChild(roller);
        
        roller.RollFinnished += (value) => EmitSignal(SignalName.RollFinnished, value);
        roller.RollStarted += () => EmitSignal(SignalName.RollStarted);
        
        roller.DiceSet = _diceSet;
        roller.RollerColor = _rollerColor;
        roller.RollerSize = _rollerSize;
        roller.Interactive = _interactive;
    }
    
    /// <summary>
    /// Start a physics simulated roll
    /// </summary>
    public void Roll()
    {
        roller?.Roll();
    }
    
    /// <summary>
    /// Start a quick roll that just rotates to a computer generated result
    /// </summary>
    public void QuickRoll()
    {
        roller?.QuickRoll();
    }
    
    /// <summary>
    /// Rotate the dices to an externally given result
    /// </summary>
    public void ShowFaces(int[] result)
    {
        roller?.ShowFaces(result);
    }
    
    /// <summary>
    /// Returns a dictionary with individual dice results, having dice names as keys
    /// </summary>
    public Dictionary PerDiceResult()
    {
        if (roller == null)
            return new Dictionary();
        return roller.PerDiceResult();
    }
}