#if TOOLS
using Godot;
using System;

/// <summary>
/// Custom property editor for DiceShape that displays as a dropdown
/// </summary>
[Tool]
public partial class DiceShapeEditor : EditorProperty
{
    private OptionButton optionButton;
    private bool updating = false;
    
    public DiceShapeEditor()
    {
        optionButton = new OptionButton();
        AddChild(optionButton);
        UpdateOptions();
        optionButton.ItemSelected += OnItemSelected;
    }
    
    private void OnItemSelected(long index)
    {
        if (updating) return;
        
        var selected = optionButton.GetItemText((int)index);
        EmitChanged(GetEditedProperty(), new DiceShape(selected), "", true);
    }
    
    private void UpdateOptions()
    {
        optionButton.Clear();
        foreach (var shape in DiceShape.Options())
        {
            var icon = DiceShape.IconForShape(shape);
            optionButton.AddIconItem(icon, shape);
        }
    }
    
    public override void _SetReadOnly(bool readOnly)
    {
        optionButton.Disabled = readOnly;
    }
    
    private int GetIndexByText(string text)
    {
        for (int i = 0; i < optionButton.ItemCount; i++)
        {
            if (optionButton.GetItemText(i) == text)
                return i;
        }
        return -1;
    }
    
    public override void _UpdateProperty()
    {
        var value = GetEditedObject().Get(GetEditedProperty()).As<DiceShape>();
        SetControlValue(value);
    }
    
    public void Setup(string propertyName, DiceShape initialValue)
    {
        UpdateOptions();
        SetControlValue(initialValue);
    }
    
    private void SetControlValue(DiceShape value)
    {
        if (value == null)
            return;
            
        updating = true;
        var idx = GetIndexByText(value.Name);
        if (idx >= 0)
        {
            optionButton.Selected = idx;
        }
        updating = false;
    }
}
#endif