using Godot;
using Godot.Collections;
using System.Linq;

/// <summary>
/// Manages loading and displaying saved dice set presets
/// </summary>
public partial class PresetLoader : ConfirmationDialog
{
    private const string DicesetDir = "user://dicesets_v1/";
    
    private ItemList itemList;
    private Array<string> presetFiles = new();
    
    [Signal]
    public delegate void PresetSelectedEventHandler(string presetName);
    
    public override void _Ready()
    {
        itemList = GetNode<ItemList>("MarginContainer/ItemList");
        
        if (itemList != null)
        {
            itemList.ItemActivated += OnItemActivated;
        }
        
        Confirmed += OnConfirmed;
        Reload();
    }
    
    public void Reload()
    {
        presetFiles.Clear();
        
        if (itemList != null)
        {
            itemList.Clear();
        }
        
        var dir = DirAccess.Open(DicesetDir);
        if (dir == null)
        {
            GD.Print("Preset directory does not exist yet");
            return;
        }
        
        dir.ListDirBegin();
        string fileName = dir.GetNext();
        
        while (!string.IsNullOrEmpty(fileName))
        {
            if (!dir.CurrentIsDir() && fileName.EndsWith(".diceset"))
            {
                string presetName = fileName.Replace(".diceset", "");
                presetFiles.Add(presetName);
                
                if (itemList != null)
                {
                    itemList.AddItem(presetName);
                }
            }
            fileName = dir.GetNext();
        }
        
        dir.ListDirEnd();
    }
    
    private void OnItemActivated(long index)
    {
        if (index >= 0 && index < presetFiles.Count)
        {
            string presetName = presetFiles[(int)index];
            EmitSignal(SignalName.PresetSelected, presetName);
        }
    }
    
    private void OnConfirmed()
    {
        var selectedItems = itemList?.GetSelectedItems();
        if (selectedItems != null && selectedItems.Length > 0)
        {
            int index = selectedItems[0];
            if (index >= 0 && index < presetFiles.Count)
            {
                string presetName = presetFiles[index];
                EmitSignal(SignalName.PresetSelected, presetName);
            }
        }
    }
    
    public string GetSelectedPreset()
    {
        var selectedItems = itemList?.GetSelectedItems();
        if (selectedItems != null && selectedItems.Length > 0)
        {
            int index = selectedItems[0];
            if (index >= 0 && index < presetFiles.Count)
            {
                return presetFiles[index];
            }
        }
        return null;
    }
}