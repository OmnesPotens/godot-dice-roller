using Godot;
using Godot.Collections;
using System;
using System.Linq;

/// <summary>
/// Manages loading and displaying saved dice set presets
/// </summary>
[GlobalClass]
public partial class PresetLoader : ConfirmationDialog
{
    private const string DicesetDir = "user://dicesets_v1/";
    private static readonly Texture2D DeleteIcon = GD.Load<Texture2D>("res://examples/dice_roller/delete-icon.svg");

    private enum ButtonId
    {
        Delete
    }
    
    private ItemList _itemList;
    private readonly Dictionary<string, DiceSet> _presets = new();
    
    public event Action<string> PresetSelected;
    
    public override void _Ready()
    {
        // Note: This script now expects a Tree node at this path, not an ItemList.
        // Please update your PresetLoader.tscn scene accordingly.
        _itemList = GetNode<ItemList>("VBoxContainer/ItemList");
        _itemList.ItemSelected += OnItemSelected;
        _itemList.ItemClicked += OnItemClicked;
        
        Confirmed += OnConfirmed;
        Reload();
    }
    
    public void Reload()
    {
        LoadPresets();
        UpdateItemList();
    }

    private void LoadPresets()
    {
        _presets.Clear();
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
                var diceSet = ReadPreset(presetName);
                if (diceSet != null)
                {
                    _presets[presetName] = diceSet;
                }
            }
            fileName = dir.GetNext();
        }

        dir.ListDirEnd();
    }

    private DiceSet ReadPreset(string presetName)
    {
        var config = new ConfigFile();
        var error = config.Load(DicesetDir + presetName + ".diceset");

        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to load preset: {presetName}, Error: {error}");
            return null;
        }

        var value = config.GetValue("default", "dice_set");
        if (value.Obj is DiceSet diceSet)
        {
            return diceSet;
        }

        GD.PrintErr($"Failed to cast preset '{presetName}' to DiceSet.");
        return null;
    }

    private void UpdateItemList()
    {
        _itemList.Hide();
        _itemList.Clear();
        _itemList.MaxColumns = 1;
        _itemList.SelectMode = ItemList.SelectModeEnum.Single;

        foreach (var (presetName, diceSet) in _presets)
        {
            var preset = _presets[presetName];
            var itemIndex = _itemList.AddItem(presetName);

            int i = 1;
            foreach (var dice in preset.Dice)
            {
                if (i >= _itemList.MaxColumns)
                {
                    _itemList.MaxColumns = i + 1;
                }
                _itemList.SetItemIcon(itemIndex, dice.Shape.Icon());
                _itemList.SetItemIconModulate(itemIndex, dice.Color);
                i++;
            }
        }
        _itemList.MaxColumns++;
        _itemList.Show();
    }

    private void OnItemSelected(long index)
    {
        int idx = (int)index;
        string presetName = _itemList.GetItemText(idx);

        if (presetName == "") GD.PrintErr("No item selected");

        PresetSelected?.Invoke(presetName);
    }

    private void OnItemClicked(long index, Vector2 atPosition, long mouseButtonIndex)
    {
        int idx = (int)index;
        string presetName = _itemList.GetItemText(idx);

        if (presetName != "" && (int)mouseButtonIndex == (int)ButtonId.Delete)
        {
            DeletePreset(presetName);
            _itemList.RemoveItem(idx);
        }
    }

    private void DeletePreset(string presetName)
    {
        var dicesetFile = DicesetDir.PathJoin(presetName + ".diceset");
        var error = DirAccess.RemoveAbsolute(dicesetFile);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to delete preset '{presetName}': {error}");
        }
        else
        {
            _presets.Remove(presetName);
        }
    }
    
    private void OnConfirmed()
    {
        var selectedItems = _itemList.GetSelectedItems();
        if (selectedItems.Length > 0)
        {
            string presetName = _itemList.GetItemText(selectedItems[0]);
            PresetSelected?.Invoke(presetName);
        }
    }
    
    public string GetSelectedPreset()
    {
        var items = _itemList.GetSelectedItems();

        return _itemList.GetItemText(items.First());
    }
}