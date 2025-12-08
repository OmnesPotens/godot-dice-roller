#if TOOLS
using Godot;

/// <summary>
/// Main editor plugin for the Dice Roller addon
/// </summary>
[Tool]
public partial class DiceRollerPlugin : EditorPlugin
{
    private DiceShapeInspector diceShapeInspector;
    
    public override void _EnterTree()
    {
        // Plugin initialization
        GD.Print("Loading Dice Roller Plugin (C# version)");
        
        // Add custom type for DiceShape (for easy creation in editor)
        var icon = GD.Load<Texture2D>("res://addons/dice_roller/dice/d6_dice/d6_dice.svg");
        AddCustomType("DiceShape", "Resource", GD.Load<Script>("res://addons/dice_roller/DiceShape.cs"), icon);

        // Add custom type for DiceSet
        var diceSetIcon = GD.Load<Texture2D>("res://addons/dice_roller/dice/d12_dice/d12-texture.svg");
        AddCustomType("DiceSet", "Resource", GD.Load<Script>("res://addons/dice_roller/DiceSet.cs"), diceSetIcon);

        // Add custom inspector
        diceShapeInspector = new DiceShapeInspector();
        AddInspectorPlugin(diceShapeInspector);
    }
    
    public override void _ExitTree()
    {
        // Clean-up of the plugin
        if (diceShapeInspector != null)
        {
            RemoveInspectorPlugin(diceShapeInspector);
            diceShapeInspector = null;
        }
        
        RemoveCustomType("DiceShape");
        RemoveCustomType("DiceSet");

        GD.Print("Unloading Dice Roller Plugin (C# version)");
    }
}
#endif