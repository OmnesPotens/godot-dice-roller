using Godot;
using Godot.Collections;

/// <summary>
/// A Control holding an actionable Dice Roller in a SubViewport
/// </summary>
[GlobalClass]
public partial class DiceRollerControl : SubViewportContainer
{
    private static readonly PackedScene DiceRollerScene = GD.Load<PackedScene>("res://addons/dice_roller/dice_roller/dice_roller.tscn");
    
    // This private property is exposed to the editor. It is of type `Resource` to prevent
    // a known issue in Godot's C# integration where custom resources can cause an
    // InvalidCastException on initial load in the editor. The property name `dice_set`
    // is used to ensure it appears as "Dice Set" in the Godot inspector.
    [Export(PropertyHint.ResourceType, "DiceSet")]
    private Resource dice_set
    {
        get => _diceSet;
        set
        {
            // The setter performs a safe cast. If the value from the editor is a valid
            // DiceSet or null, it's passed to the public property. If it's a generic
            // Resource (during the problematic load phase), it's ignored, preventing the crash.
            if (value is DiceSet ds)
            {
                DiceSet = ds;
            }
            else if (value == null)
            {
                DiceSet = null;
            }
        }
    }

    /// <summary>
    /// The DiceSet resource used by the roller. This property provides type-safe
    /// access for C# code and is not directly exposed to the editor.
    /// </summary>
    public DiceSet DiceSet
    {
        get => _diceSet;
        set
        {
            if (roller == null)
            {
                // Before the roller is ready, just update the backing field.
                _diceSet = value ?? new();
            }
            else
            {
                // Once the roller exists, delegate setting the DiceSet to it.
                roller.DiceSet = value;
                _diceSet = roller.DiceSet ?? new();
            }
        }
    }
    private DiceSet _diceSet = new();
    private bool _isRolling = false;
    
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

    public static Vector3 DefaultRollerSize = new Vector3(9, 12, 5);
    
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
    private Vector3 _rollerSize = DefaultRollerSize;
    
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
    
    [Export(PropertyHint.Range, "1,30,1")]
    public double RollTimeout
    {
        get => _rollTimeout;
        set
        {
            _rollTimeout = value;
            if (_rollTimeoutTimer != null)
                _rollTimeoutTimer.WaitTime = value;
        }
    }
    private double _rollTimeout = 10.0;
    
    [Signal]
    public delegate void RollStartedEventHandler();
    
    [Signal]
    public delegate void RollFinishedEventHandler(int value);
    
    private DiceRoller roller = null!;
    private SubViewport viewport = null!;
    private Timer _rollTimeoutTimer = null!;
    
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
        
        _rollTimeoutTimer = new Timer
        {
            Name = "RollTimeoutTimer",
            WaitTime = RollTimeout,
            OneShot = true,
        };
        _rollTimeoutTimer.Timeout += OnRollTimeout;
        AddChild(_rollTimeoutTimer);
        
        // Connect to the roller's signals and proxy them
        roller.RollFinished += OnRollerRollFinished;
        roller.RollStarted += OnRollerRollStarted;
        
        // Re-apply the properties now that the roller is instantiated.
        // Using the property setters ensures the roller gets the correct values that may have been set by the editor.
        DiceSet = _diceSet;
        RollerColor = _rollerColor;
        RollerSize = _rollerSize;
        Interactive = _interactive;
    }
    
    private void OnRollerRollStarted()
    {
        _isRolling = true;
        _rollTimeoutTimer.Start();
        EmitSignal(SignalName.RollStarted);
    }

    private void OnRollerRollFinished(int value)
    {
        if (!_isRolling) return; // Already finished by timeout
        _isRolling = false;
        _rollTimeoutTimer.Stop();
        EmitSignal(SignalName.RollFinished, value);
    }

    private void OnRollTimeout()
    {
        if (!_isRolling || roller == null) return;

        GD.Print("Roll timed out. Forcing finish.");
        roller.ForceFinish();

        var results = roller.PerDiceResult();
        int total = 0;
        foreach (var key in results.Keys)
        {
            // Ensure the value is a valid number before adding.
            if (results[key].VariantType == Variant.Type.Int || results[key].VariantType == Variant.Type.Float)
            {
                total += results[key].AsInt32();
            }
        }

        // By calling OnRollerRollFinished, we ensure the state is cleaned up
        // and the final signal is emitted. The _isRolling flag prevents this
        // from running twice if the roller's own signal arrives later.
        OnRollerRollFinished(total);
    }
    
    /// <summary>
    /// Start a physics simulated roll
    /// </summary>
    public void Roll()
    {
        if (_isRolling) return;
        roller?.Roll();
    }
    
    /// <summary>
    /// Start a quick roll that just rotates to a computer generated result
    /// </summary>
    public void QuickRoll()
    {
        if (_isRolling) return;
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