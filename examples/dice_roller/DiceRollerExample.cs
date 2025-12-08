using Godot;
using Godot.Collections;
using System;

/// <summary>
/// Example scene demonstrating dice roller usage
/// </summary>
public partial class DiceRollerExample : Control
{
    private Label resultLabel;
    private Label diceLabel;
    private DiceRollerControl diceRollerControl;
    private DiceSetEditor diceSetEditor;
    private Button rollButton;
    private Button quickRollButton;
    private Button editDiceSetButton;
    
    public override void _Ready()
    {
        // Get node references using unique names
        resultLabel = GetNode<Label>("%ResultLabel");
        diceLabel = GetNode<Label>("%DiceLabel");
        diceRollerControl = GetNode<DiceRollerControl>("%DiceRollerControl");
        diceSetEditor = GetNode<DiceSetEditor>("%DiceSetEditor");
        rollButton = GetNode<Button>("%RollButton");
        quickRollButton = GetNode<Button>("%QuickRollButton");
        editDiceSetButton = GetNode<Button>("%EditDiceSetButton");
        
        // Connect C# events
        diceRollerControl.RollFinished += OnDiceRollerControlRollFinished;
        diceRollerControl.RollStarted += OnDiceRollerControlRollStarted;
        rollButton.Pressed += OnRollButtonPressed;
        quickRollButton.Pressed += OnQuickRollButtonPressed;
        editDiceSetButton.Pressed += OnEditDiceSetButtonPressed;
        diceSetEditor.Confirmed += OnDiceSetEditorConfirmed;
        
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
    
    private void OnDiceRollerControlRollFinished(int result)
    {
        resultLabel.Text = $"Result: {result}";
        var perDiceResult = diceRollerControl.PerDiceResult();
        diceLabel.Text = FormatDiceResults(perDiceResult);
    }
    
    private void OnDiceRollerControlRollStarted()
    {
        resultLabel.Text = "Rolling...";
        var perDiceResult = diceRollerControl.PerDiceResult();
        diceLabel.Text = FormatDiceResults(perDiceResult);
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
        diceSetEditor.SetDiceSet(diceRollerControl.DiceSet);
        diceSetEditor.Show();
        diceSetEditor.PopupCentered();
    }
    
    private void OnDiceSetEditorConfirmed()
    {
        var newDiceSet = diceSetEditor.GetDiceSet();
        diceRollerControl.DiceSet = newDiceSet;
        // The example scene automatically adjusts the roller size based on the number of dice.
        // This is optional behavior. You can comment out the line below to disable it.
        AdjustRollerSize(newDiceSet.Dice.Count);
    }
    
    // Optional: Dynamic dice set adjustment based on count
    private void AdjustRollerSize(int diceCount)
    {
        float sizeFactor = Mathf.Sqrt(diceCount / 3.0f) + 1.0f;
        diceRollerControl.RollerSize = new Vector3(sizeFactor, 1.0f, 5.0f) * DiceRollerControl.DefaultRollerSize;
    }
    
    // Example: Programmatically create dice set
    private void CreateCustomDiceSet()
    {
        var diceSet = new DiceSet();
        diceSet.Dice = new Array<DiceDef>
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
        AdjustRollerSize(diceSet.Dice.Count);
    }
}