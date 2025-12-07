using Godot;
using Godot.Collections;

/// <summary>
/// Example scene demonstrating dice roller usage
/// </summary>
public partial class DiceRollerExample : Control
{
    private Label resultLabel;
    private Label dicesLabel;
    private DiceRollerControl diceRollerControl;
    private Button rollButton;
    private Button quickRollButton;
    
    public override void _Ready()
    {
        // Get node references using unique names
        resultLabel = GetNode<Label>("%ResultLabel");
        dicesLabel = GetNode<Label>("%DicesLabel");
        diceRollerControl = GetNode<DiceRollerControl>("%DiceRollerControl");
        rollButton = GetNode<Button>("%RollButton");
        quickRollButton = GetNode<Button>("%QuickRollButton");
        
        // Connect signals
        diceRollerControl.RollFinnished += OnDiceRollerControlRollFinnished;
        diceRollerControl.RollStarted += OnDiceRollerControlRollStarted;
        rollButton.Pressed += OnRollButtonPressed;
        quickRollButton.Pressed += OnQuickRollButtonPressed;
        
        // Temporary hack to avoid small widgets in Android
        if (OS.GetName() == "Android")
        {
            var androidTheme = GD.Load<Theme>("res://examples/dice_roller/android_theme.tres");
            if (androidTheme != null)
                Theme = androidTheme;
        }
        
        resultLabel.Text = "Ready to Roll";
    }
    
    private void OnRollButtonPressed()
    {
        diceRollerControl.Roll(); // Physics simulation roll
    }
    
    private void OnQuickRollButtonPressed()
    {
        diceRollerControl.QuickRoll(); // Quick rotate roll
    }
    
    private void OnDiceRollerControlRollFinnished(int result)
    {
        resultLabel.Text = $"Result: {result}";
        var perDiceResult = diceRollerControl.PerDiceResult();
        dicesLabel.Text = FormatDiceResults(perDiceResult);
    }
    
    private void OnDiceRollerControlRollStarted()
    {
        resultLabel.Text = "Rolling...";
        var perDiceResult = diceRollerControl.PerDiceResult();
        dicesLabel.Text = FormatDiceResults(perDiceResult);
    }
    
    private string FormatDiceResults(Dictionary results)
    {
        if (results.Count == 0)
            return "{}";
            
        var parts = new System.Collections.Generic.List<string>();
        foreach (var key in results.Keys)
        {
            parts.Add($"{key}: {results[key]}");
        }
        return $"{{{string.Join(", ", parts)}}}";
    }
    
    // Optional: Add dice set editor functionality
    public void OnEditDiceSetButtonPressed()
    {
        // Implementation for dice set editor would go here
        GD.Print("Edit dice set - to be implemented");
    }
    
    // Optional: Dynamic dice set adjustment based on count
    private void AdjustRollerSize(int diceCount)
    {
        float sizeFactor = Mathf.Sqrt(diceCount / 3.0f);
        diceRollerControl.RollerSize = new Vector3(
            sizeFactor * 9.0f,
            12.0f,
            sizeFactor * 5.0f
        );
    }
    
    // Example: Programmatically create dice set
    private void CreateCustomDiceSet()
    {
        var diceSet = new Array<DiceDef>
        {
            new DiceDef
            {
                Name = "red",
                Color = Colors.Red,
                Shape = new DiceShape("D6")
            },
            new DiceDef
            {
                Name = "blue",
                Color = Colors.Blue,
                Shape = new DiceShape("D20")
            },
            new DiceDef
            {
                Name = "green",
                Color = Colors.Green,
                Shape = new DiceShape("D8")
            }
        };
        
        diceRollerControl.DiceSet = diceSet;
        AdjustRollerSize(diceSet.Count);
    }
}