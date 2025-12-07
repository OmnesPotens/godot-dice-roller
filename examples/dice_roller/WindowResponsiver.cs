using Godot;

/// <summary>
/// Resizes the parent (expected to be a Dialog) to fit into the screen when it is resized.
/// </summary>
[GlobalClass]
public partial class WindowResponsiver : Node
{
    /// <summary>
    /// Size for the parent to be expanded if available.
    /// </summary>
    [Export]
    public Vector2I Size { get; set; } = new Vector2I(800, 500);

    public override void _Ready()
    {
        // Defer the first resize to ensure the parent is fully initialized.
        Callable.From(Resize).CallDeferred();
        GetTree().Root.SizeChanged += Resize;
    }

    public override void _ExitTree()
    {
        // Disconnect signal to prevent memory leaks.
        if (GetTree()?.Root != null)
        {
            GetTree().Root.SizeChanged -= Resize;
        }
    }

    /// <summary>
    /// Changes parent size (supposedly a Dialog) to fit within the viewport.
    /// </summary>
    public void Resize()
    {
        if (GetParent() is not AcceptDialog parent)
        {
            GD.PushWarning("WindowResponsiver should be a child of an AcceptDialog to work.");
            return;
        }

        // TODO: Use theme frame size instead of magic numbers
        var frameSize = new Vector2I(22, 46);
        var screenSize = GetTree().Root.Size;
        
        parent.Size = Size.Min(screenSize - frameSize);
        // Also when resized, as Godot 4.4.1, it loses the centered position
        parent.Position = (screenSize - parent.Size) / 2;
    }
}

