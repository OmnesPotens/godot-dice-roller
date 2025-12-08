#if TOOLS
using Godot;
using Godot.Collections;
using System.Collections.Generic;

/// <summary>
/// Custom inspector plugin for DiceShape resource properties
/// </summary>
[Tool]
public partial class DiceShapeInspector : EditorInspectorPlugin
{
    public override bool _CanHandle(GodotObject @object)
    {
        // This plugin can handle any object
        return true;
    }
    
    private Dictionary GetPropertyInfo(GodotObject obj, string propertyName)
    {
        var props = obj.GetPropertyList();
        foreach (var prop in props)
        {
            var dict = (Dictionary)prop;
            if (dict["name"].AsString() == propertyName)
            {
                return dict;
            }
        }
        return new Dictionary();
    }
    
    public override bool _ParseProperty(
        GodotObject @object,
        Variant.Type type,
        string name,
        PropertyHint hintType,
        string hintString,
        PropertyUsageFlags usageFlags,
        bool wide)
    {
        var propInfo = GetPropertyInfo(@object, name);
        if (propInfo.Count == 0)
            return false;
            
        // Check if this is a resource property
        if (!propInfo.ContainsKey("hint") || (PropertyHint)(int)propInfo["hint"] != PropertyHint.ResourceType)
            return false;
            
        // Check if it's a DiceShape resource
        // Use hint_string for nested properties since class_name is only for top-level
        string className = propInfo.ContainsKey("hint_string") ? propInfo["hint_string"].AsString() : "";
        if (className != "DiceShape")
            return false;
            
        // Create custom editor
        var editor = new DiceShapeEditor();
        var currentValue = @object.Get(name).As<DiceShape>();
        editor.Setup(name, currentValue);
        AddPropertyEditor(name, editor);
        
        return true;
    }
}
#endif