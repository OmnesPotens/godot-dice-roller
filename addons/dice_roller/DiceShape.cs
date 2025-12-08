using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Resource for defining dice shapes
/// </summary>
[Tool]
[GlobalClass]
public partial class DiceShape : Resource
{
    [Export]
    public string Name
    {
        get => _name;
        set
        {
            if (!_registry.ContainsKey(value))
            {
                GD.PushWarning($"DiceShape: setting UNREGISTERED shape '{value}'");
            }
            _name = value;
        }
    }
    private string _name = "D6";
    
    private static Dictionary<string, Type> _registry = new()
    {
        { "D4", typeof(D4Dice) },
        { "D6", typeof(D6Dice) },
        { "D8", typeof(D8Dice) },
        { "D10", typeof(D10Dice) },
        { "D10x10", typeof(D10x10Dice) },
        { "D12", typeof(D12Dice) },
        { "D20", typeof(D20Dice) }
    };
    
    private static Dictionary<string, int> shapesToSides = new()
    {
        { "D6", 6 },
        { "D4", 4 },
        { "D8", 8 },
        { "D10", 10 },
        { "D10x10", 100 },
        { "D20", 20 }
    };
    
    private static Dictionary<int, string> sidesToShapes = InvertDict(shapesToSides);
    
    private static Dictionary<int, string> InvertDict(Dictionary<string, int> dict)
    {
        var result = new Dictionary<int, string>();
        foreach (var kvp in dict)
        {
            result[kvp.Value] = kvp.Key;
        }
        return result;
    }
    
    public DiceShape() : this("D6") { }
    
    public DiceShape(string shapeName)
    {
        if (!_registry.ContainsKey(shapeName))
        {
            GD.PushWarning($"DiceShape id '{shapeName}' is not registered. Available keys: {string.Join(", ", _registry.Keys)}");
        }
        _name = shapeName;
    }
    
    public static Texture2D IconForShape(string shape)
    {
        if (!_registry.ContainsKey(shape))
            shape = "D6";
            
        var diceType = _registry[shape];
        var iconMethod = diceType.GetMethod("Icon", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        return (Texture2D)iconMethod?.Invoke(null, null);
    }
    
    public Texture2D Icon()
    {
        return IconForShape(_name);
    }
    
    public PackedScene Scene()
    {
        if (!_registry.ContainsKey(_name))
            return IconForScene("D6");
            
        var diceType = _registry[_name];
        var sceneMethod = diceType.GetMethod("Scene", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        return (PackedScene)sceneMethod?.Invoke(null, null);
    }
    
    private static PackedScene IconForScene(string shape)
    {
        if (!_registry.ContainsKey(shape))
            shape = "D6";
            
        var diceType = _registry[shape];
        var sceneMethod = diceType.GetMethod("Scene", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        return (PackedScene)sceneMethod?.Invoke(null, null);
    }
    
    public static void ClearRegistry()
    {
        _registry.Clear();
    }
    
    public static bool Register(string id, Type diceClass)
    {
        GD.PushWarning($"DiceShape: registering '{id}'");
        if (_registry.ContainsKey(id))
        {
            GD.PushWarning($"DiceShape '{id}' is already registered");
        }
        _registry[id] = diceClass;
        return true;
    }
    
    public static string[] Options()
    {
        return _registry.Keys.ToArray();
    }
    
    public override string ToString()
    {
        return _name;
    }
    
    public bool Equals(DiceShape other)
    {
        return other != null && _name == other._name;
    }
    
    public static DiceShape FromSides(int sides)
    {
        GD.PushWarning($"Legacy setting DiceDef.sides with value: {sides}");
        return new DiceShape(sidesToShapes.GetValueOrDefault(sides, "D6"));
    }
}