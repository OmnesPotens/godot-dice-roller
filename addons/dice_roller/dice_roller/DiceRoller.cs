using Godot;
using Godot.Collections;
using System.Linq;

/// <summary>
/// Main dice roller node that manages multiple dice in a rolling box
/// </summary>
[GlobalClass]
public partial class DiceRoller : Node3D
{
    private const float Margin = 1.0f;
    private const float LaunchHeight = Dice.DiceSize * 5.0f;
    
    [Export]
    public DiceSet DiceSet
    {
        get => _diceSet;
        set
        {
            if (_rolling)
            {
                // Wait for roll to finish before changing dice set
                return;
            }
            _diceSet = value;
            ReloadDices();
        }
    }
    private DiceSet _diceSet = new();
    
    [Export]
    public Color RollerColor
    {
        get => _rollerColor;
        set
        {
            _rollerColor = value;
            var csgBox = GetNodeOrNull<CsgBox3D>("RollerBox/CSGBox3D");
            if (csgBox?.Material is StandardMaterial3D mat)
            {
                mat.AlbedoColor = value;
            }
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
            var rollerBox = GetNodeOrNull<RollerBox>("RollerBox");
            if (rollerBox != null)
            {
                rollerBox.Width = value.X;
                rollerBox.Height = value.Y;
                rollerBox.Depth = value.Z;
                ReloadDices();
            }
        }
    }
    private Vector3 _rollerSize = new Vector3(9, 12, 5);
    
    [Export]
    public bool Interactive { get; set; } = false;
    
    [Signal]
    public delegate void RollFinishedEventHandler(int value);
    
    [Signal]
    public delegate void RollStartedEventHandler();
    
    private System.Collections.Generic.List<Dice> dices = new();
    private Dictionary result = new();
    private bool _rolling = false;
    
    public bool Rolling => _rolling;
    
    public int TotalValue
    {
        get
        {
            int total = 0;
            foreach (string key in result.Keys)
            {
                total += result[key].AsInt32();
            }
            return total;
        }
    }
    
    public override void _Ready()
    {
        var csgBox = GetNode<CsgBox3D>("RollerBox/CSGBox3D");
        if (csgBox.Material is StandardMaterial3D mat)
        {
            mat.AlbedoColor = _rollerColor;
        }
        
        var rollerBox = GetNode<RollerBox>("RollerBox");
        rollerBox.Width = _rollerSize.X;
        rollerBox.Height = _rollerSize.Y;
        rollerBox.Depth = _rollerSize.Z;
        
        if (_diceSet.Dice.Count == 0)
        {
            SetDefaultDiceSet();
        }
    }
    
    public Dictionary PerDiceResult()
    {
        return result;
    }
    
    private void SetDefaultDiceSet()
    {
        _diceSet = new DiceSet();
        _diceSet.Dice = new Array<DiceDef>
        {
            new DiceDef
            {
                Name = "red",
                Color = Colors.Firebrick,
                Shape = new DiceShape("D6")
            },
            new DiceDef
            {
                Name = "yellow",
                Color = Colors.Goldenrod,
                Shape = new DiceShape("D6")
            }
        };
        ReloadDices();
    }
    
    private void EnsureValidAndUniqueDiceNames()
    {
        var usedNames = new System.Collections.Generic.HashSet<string>();
        
        foreach (var dice in _diceSet.Dice)
        {
            string namePrefix = !string.IsNullOrEmpty(dice.Name) ? dice.Name : "dice";
            string diceName = namePrefix;
            
            for (int i = result.Count + 1; i < 100; i++)
            {
                if (!usedNames.Contains(diceName))
                    break;
                diceName = $"{namePrefix}{i}";
            }
            
            usedNames.Add(diceName);
            dice.Name = diceName;
        }
    }
    
    public void Roll()
    {
        if (_rolling) return;
        
        result = new Dictionary();
        _rolling = true;
        
        foreach (var dice in dices)
        {
            dice.Roll();
        }
        
        EmitSignal(SignalName.RollStarted);
    }
    
    public void Prepare()
    {
        if (_rolling) return;
        
        foreach (var dice in dices)
        {
            dice.Stop();
        }
    }
    
    private void ClearDices()
    {
        foreach (var dice in dices)
        {
            RemoveChild(dice);
            dice.QueueFree();
        }
        dices.Clear();
    }
    
    private void ReloadDices()
    {
        if (_diceSet == null || _diceSet.Dice.Count == 0)
        {
            SetDefaultDiceSet();
            return;
        }
        
        ClearDices();
        EnsureValidAndUniqueDiceNames();
        
        foreach (var diceDef in _diceSet.Dice)
        {
            AddDiceScene(diceDef);
        }
        
        RepositionDices();
    }
    
    private void AddDiceScene(DiceDef diceDef)
    {
        PackedScene packedScene;
        
        if (diceDef.Shape == null)
        {
            GD.PushWarning($"Shapeless dice def {diceDef.Name}");
            packedScene = new DiceShape("D6").Scene();
        }
        else
        {
            packedScene = diceDef.Shape.Scene();
        }
        
        var scene = packedScene.Instantiate<Dice>();
        scene.Name = diceDef.Name;
        scene.DiceColor = diceDef.Color;
        scene.RollFinished += (value) => OnFinishedDiceRolling(value, diceDef.Name);
        
        AddChild(scene);
        dices.Add(scene);
    }
    
    private Vector2I DicesArrangement(int ndices, float width, float height)
    {
        int firstCols = Mathf.CeilToInt(Mathf.Sqrt(ndices * width / height));
        int rows = Mathf.CeilToInt(ndices / (float)firstCols);
        int cols = Mathf.CeilToInt(ndices / (float)rows);
        return new Vector2I(cols, rows);
    }
    
    private void RepositionDices()
    {
        float spanX = _rollerSize.X - Margin * 2;
        float spanZ = _rollerSize.Z - Margin * 2;
        
        var arrangement = DicesArrangement(dices.Count, spanX, spanZ);
        int cols = arrangement.X;
        int rows = arrangement.Y;
        int lastRowCols = dices.Count % cols != 0 ? dices.Count % cols : cols;
        
        for (int i = 0; i < dices.Count; i++)
        {
            var dice = dices[i];
            int col = i % cols;
            int row = i / cols;
            int actualCols = (row == rows - 1) ? lastRowCols : cols;
            
            float diceX = -spanX / 2 + spanX / actualCols * (0.5f + col);
            float diceZ = -spanZ / 2 + spanZ / rows * (0.5f + row);
            
            dice.Position = new Vector3(diceX, LaunchHeight, diceZ);
            dice.UpdateOriginalPosition(dice.Position);
        }
    }
    
    private void OnFinishedDiceRolling(int number, string diceName)
    {
        result[diceName] = number;
        
        if (result.Count < dices.Count)
            return;
            
        _rolling = false;
        EmitSignal(SignalName.RollFinished, TotalValue);
    }
    
    public override void _Input(InputEvent @event)
    {
        if (_rolling || !Interactive) return;
        
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
            {
                Prepare();
            }
            else if (!mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
            {
                Roll();
            }
            else if (mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Right)
            {
                QuickRoll();
            }
        }
    }
    
    /// <summary>
    /// Forces all currently rolling dice to stop and report their current value.
    /// This is used to resolve rolls that get stuck due to physics engine quirks.
    /// </summary>
    public void ForceFinish()
    {
        if (!_rolling) return;

        foreach (var dice in dices)
        {
            if (result.ContainsKey(dice.Name))
            {
                continue;
            }

            // Stop the die's physics movement
            if (dice is RigidBody3D rb)
            {
                rb.LinearVelocity = Vector3.Zero;
                rb.AngularVelocity = Vector3.Zero;
                rb.Sleeping = true;
            }

            // Manually read the value by finding which face normal is pointing up the most.
            var sidesField = dice.GetType().GetField("sides", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (sidesField == null || sidesField.GetValue(dice) is not System.Collections.Generic.Dictionary<int, Vector3> sides)
            {
                GD.PrintErr($"Could not read 'sides' dictionary from dice '{dice.Name}'. Reporting 0.");
                OnFinishedDiceRolling(0, dice.Name);
                continue;
            }

            int bestValue = 0;
            float maxDot = -2.0f; // Lower than any possible dot product (-1 to 1)

            foreach (var (value, normal) in sides)
            {
                // Transform the die's local normal vector to global/world space
                Vector3 globalNormal = dice.Basis * normal;
                float dot = globalNormal.Dot(Vector3.Up);

                if (dot > maxDot)
                {
                    maxDot = dot;
                    bestValue = value;
                }
            }
            OnFinishedDiceRolling(bestValue, dice.Name);
        }
    }
    
    public void QuickRoll()
    {
        var values = new System.Collections.Generic.List<int>();
        
        foreach (var dice in dices)
        {
            var diceValues = dice.GetType()
                .GetField("sides", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(dice) as System.Collections.Generic.Dictionary<int, Vector3>;
                
            if (diceValues != null)
            {
                var keys = diceValues.Keys.ToArray();
                int chosen = keys[GD.RandRange(0, keys.Length - 1)];
                values.Add(chosen);
            }
        }
        
        ShowFaces(values.ToArray());
        EmitSignal(SignalName.RollStarted);
    }
    
    public void ShowFaces(int[] faces)
    {
        if (_rolling) return;
        
        result = new Dictionary();
        _rolling = true;
        
        for (int i = 0; i < faces.Length && i < dices.Count; i++)
        {
            dices[i].ShowFace(faces[i]);
        }
    }
}