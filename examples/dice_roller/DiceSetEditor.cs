using Godot;
using Godot.Collections;
using System.Linq;

/// <summary>
/// Dialog for editing dice sets with preset save/load functionality
/// </summary>
[GlobalClass]
public partial class DiceSetEditor : ConfirmationDialog
{
    private const string DicesetDir = "user://dicesets_v1/";
    private static readonly Texture2D DeleteIcon = GD.Load<Texture2D>("res://examples/dice_roller/delete-icon.svg");
    private static readonly Texture2D ColorIcon = GD.Load<Texture2D>("res://examples/dice_roller/color-icon.svg");
    private static readonly Texture2D AddIcon = GD.Load<Texture2D>("res://examples/dice_roller/add-icon.svg");
    
    private enum ButtonType
    {
        Delete,
        Add
    }
    
    private enum ColumnType
    {
        Icon,
        Shape,
        Color,
        Id,
        Remove
    }
    
    private Tree tree;
    private PopupMenu shapesPopup;
    private PopupPanel colorPopup;
    private ColorPicker colorPicker;
    private LineEdit presetNameEdit;
    private HBoxContainer dicesetPreview;
    private PresetLoader presetLoader;
    
    private Button loadButton;
    private Button saveButton;
    
    public override void _Ready()
    {
        tree = GetNode<Tree>("Tree");
        shapesPopup = GetNode<PopupMenu>("SidesPopup");
        colorPopup = GetNode<PopupPanel>("ColorPopup");
        colorPicker = GetNode<ColorPicker>("ColorPopup/ColorPicker");
        presetNameEdit = GetNode<LineEdit>("PresetNameDialog/MarginContainer/VBoxContainer/PresetNameEdit");
        dicesetPreview = GetNode<HBoxContainer>("PresetNameDialog/MarginContainer/VBoxContainer/DicesetPreview");
        presetLoader = GetNode<PresetLoader>("PresetLoader");
        
        SetupDiceList();
        SetupPreset();
    }
    
    private void SetupPreset()
    {
        loadButton = AddButton("Load", false, "Load");
        saveButton = AddButton("Save", false, "Save");
        CustomAction += OnCustomAction;
        
        presetLoader.PresetSelected += OnPresetLoaderSelected;
        presetNameEdit.TextSubmitted += SavePreset;
    }
    
    private void OnCustomAction(StringName action)
    {
        switch (action)
        {
            case "Save":
                AskPresetName();
                break;
            case "Load":
                presetLoader.Reload();
                presetLoader.Show();
                break;
        }
    }
    
    private void AskPresetName()
    {
        // Clear old preview icons
        foreach (var child in dicesetPreview.GetChildren())
        {
            child.QueueFree();
        }
        
        // Add new preview icons
        foreach (var diceDef in GetDiceSet().Dice)
        {
            var iconControl = new TextureRect
            {
                Texture = diceDef.Shape.Icon()
            };
            iconControl.Modulate = diceDef.Color;
            dicesetPreview.AddChild(iconControl);
        }
        
        presetNameEdit.Text = "";
        GetNode<Window>("PresetNameDialog").PopupCentered();
        presetNameEdit.GrabFocus();
    }
    
    private void SavePreset(string presetName)
    {
        GetNode<Window>("PresetNameDialog").Hide();
        DirAccess.MakeDirRecursiveAbsolute(DicesetDir);
        
        var diceSet = GetDiceSet();
        var config = new ConfigFile();
        config.SetValue("default", "dice_set", diceSet);
        config.Save(DicesetDir + presetName + ".diceset");
    }
    
    private void OnPresetLoaderSelected(string presetName)
    {
        var diceSet = ReadPreset(presetName);
        if (diceSet != null)
        {
            SetDiceSet(diceSet);
            presetLoader.Hide();
        }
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
        
        GD.PrintErr($"Failed to cast preset '{presetName}' from loaded file to DiceSet.");
        return null;
    }
    
    private void SetupDiceList()
    {
        // Setup shapes popup
        foreach (string shapeName in DiceShape.Options())
        {
            shapesPopup.AddIconItem(DiceShape.IconForShape(shapeName), shapeName);
        }
        shapesPopup.IndexPressed += OnShapePopupIndexPressed;
        
        colorPicker.ColorChanged += OnColorPickerChanged;
        
        // Setup tree
        var root = tree.CreateItem();
        tree.SetColumnExpand((int)ColumnType.Icon, false);
        tree.SetColumnTitle((int)ColumnType.Shape, "Sides");
        tree.SetColumnExpand((int)ColumnType.Shape, false);
        tree.SetColumnTitle((int)ColumnType.Color, "Color");
        tree.SetColumnExpand((int)ColumnType.Color, false);
        tree.SetColumnTitle((int)ColumnType.Id, "Name");
        
        tree.ButtonClicked += OnTreeButtonClicked;
        tree.ItemEdited += OnTreeItemEdited;
        
        AddAddRow();
        AddDiceRow(new DiceShape("D6"), Colors.Coral, "coral dice");
        AddDiceRow(new DiceShape("D4"), Colors.Firebrick, "red dice");
    }
    
    private void OnTreeButtonClicked(TreeItem item, long column, long id, long mouseButtonIndex)
    {
        switch ((ButtonType)id)
        {
            case ButtonType.Delete:
                item.Free();
                break;
            case ButtonType.Add:
                AddDiceRow(new DiceShape("D6"), Colors.AntiqueWhite, "Dice");
                break;
        }
    }
    
    private void OnTreeItemEdited()
    {
        var item = tree.GetEdited();
        var column = tree.GetEditedColumn();
        
        switch ((ColumnType)column)
        {
            case ColumnType.Color:
                colorPicker.Color = (Color)item.GetMetadata((int)ColumnType.Color);
                var targetRect = tree.GetScreenTransform() * tree.GetCustomPopupRect();
                colorPopup.PopupOnParent((Rect2I)targetRect);
                break;
                
            case ColumnType.Shape:
                targetRect = tree.GetScreenTransform() * tree.GetCustomPopupRect();
                shapesPopup.PopupOnParent((Rect2I)targetRect);
                break;
        }
    }
    
    private void OnColorPickerChanged(Color color)
    {
        var item = tree.GetEdited();
        item.SetMetadata((int)ColumnType.Color, color);
        item.SetIconModulate((int)ColumnType.Color, color);
        item.SetIconModulate((int)ColumnType.Icon, color);
    }
    
    private void OnShapePopupIndexPressed(long index)
    {
        string shapeName = shapesPopup.GetItemText((int)index);
        var item = tree.GetEdited();
        item.SetText((int)ColumnType.Shape, shapeName);
        item.SetIcon((int)ColumnType.Icon, DiceShape.IconForShape(shapeName));
    }
    
    private void AddAddRow()
    {
        var root = tree.GetRoot();
        var item = tree.CreateItem(root);
        item.SetExpandRight((int)ColumnType.Icon, true);
        item.AddButton((int)ColumnType.Icon, AddIcon, (int)ButtonType.Add);
    }
    
    private void AddDiceRow(DiceShape shape, Color color, string id)
    {
        var root = tree.GetRoot();
        var item = tree.CreateItem(root, root.GetChildCount() - 1);
        
        item.SetIcon((int)ColumnType.Icon, shape?.Icon());
        item.SetIconMaxWidth((int)ColumnType.Icon, 32);
        item.SetIconModulate((int)ColumnType.Icon, color);
        
        item.SetCellMode((int)ColumnType.Shape, TreeItem.TreeCellMode.Custom);
        item.SetText((int)ColumnType.Shape, shape?.ToString() ?? "--");
        item.SetEditable((int)ColumnType.Shape, true);
        item.SetTextAlignment((int)ColumnType.Shape, HorizontalAlignment.Center);
        
        item.SetCellMode((int)ColumnType.Color, TreeItem.TreeCellMode.Custom);
        item.SetIcon((int)ColumnType.Color, ColorIcon);
        item.SetIconModulate((int)ColumnType.Color, color);
        item.SetMetadata((int)ColumnType.Color, color);
        item.SetEditable((int)ColumnType.Color, true);
        
        item.SetText((int)ColumnType.Id, id);
        item.SetEditable((int)ColumnType.Id, true);
        
        item.AddButton((int)ColumnType.Id, DeleteIcon, (int)ButtonType.Delete, false, "Remove");
    }
    
    public DiceSet GetDiceSet()
    {
        var diceSet = new DiceSet();
        var root = tree.GetRoot();
        
        foreach (TreeItem item in root.GetChildren())
        {
            var colorMeta = item.GetMetadata((int)ColumnType.Color);
            if (colorMeta.VariantType == Variant.Type.Nil)
                continue;
                
            var def = new DiceDef
            {
                Name = item.GetText((int)ColumnType.Id),
                Color = (Color)colorMeta,
                Shape = new DiceShape(item.GetText((int)ColumnType.Shape))
            };
            diceSet.Dice.Add(def);
        }
        
        return diceSet;
    }
    
    public void ClearDiceSet()
    {
        var root = tree.GetRoot();
        
        foreach (TreeItem item in root.GetChildren())
        {
            var colorMeta = item.GetMetadata((int)ColumnType.Color);
            if (colorMeta.VariantType == Variant.Type.Nil)
                continue;
                
            item.Free();
        }
    }
    
    public void SetDiceSet(DiceSet diceSet)
    {
        ClearDiceSet();
        
        foreach (var dice in diceSet.Dice)
        {
            AddDiceRow(dice.Shape, dice.Color, dice.Name);
        }
    }
}