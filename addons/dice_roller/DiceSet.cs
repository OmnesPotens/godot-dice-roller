using Godot;
using Godot.Collections;

/// <summary>
/// A resource that defines a set of dice.
/// The icon for this resource is set in DiceRollerPlugin.cs.
/// </summary>
[GlobalClass]
public partial class DiceSet : Resource
{
    /// <summary>
    /// The array of dice definitions that make up this set.
    /// </summary>
    [Export]
    public Array<DiceDef> Dice { get; set; } = new();
}

