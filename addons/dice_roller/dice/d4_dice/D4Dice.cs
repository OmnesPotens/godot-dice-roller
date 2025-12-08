using Godot;

/// <summary>
/// Four-sided tetrahedron dice
/// </summary>
/// <remarks>
/// Mathematical background:
/// - Equilateral triangle height: side * sqrt(3)/2 = side * 0.8660254037844386
/// - Center of equilateral triangle: 1/3 of triangle height
/// - Center of rectangle: 1/2
/// - Vertical adjustment: +1/2 - 1/3 = +1/6 of the side
/// - Tetrahedron edges are diagonals of 2m side square: 2*sqrt(2) = 2.828427124746190
/// - Height ≈ 2.6
/// </remarks>
[GlobalClass]
public partial class D4Dice : Dice
{
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d4_dice/d4_dice.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d4_dice/d4_dice.tscn");
    }
    
    public D4Dice()
    {
        sides = new()
        {
            { 1, new Vector3(1, -1, -1) },
            { 2, new Vector3(-1, -1, 1) },
            { 3, new Vector3(1, 1, 1) },
            { 4, new Vector3(-1, 1, -1) }
        };
        
        highlightOrientation = new()
        {
            { 1, sides[2] },
            { 2, sides[3] },
            { 3, sides[4] },
            { 4, sides[1] }
        };
    }
    
    public override void _Ready()
    {
        base._Ready();
        
        // Adjust collider points
        var colliderPoints = new Vector3[sides.Count];
        int i = 0;
        foreach (var point in sides.Values)
        {
            colliderPoints[i++] = DiceSize / 2.0f * point;
        }
        
        if (collider?.Shape is ConvexPolygonShape3D shape)
        {
            shape.Points = colliderPoints;
        }
        
        // Adjust highlight
        var hl = GetNodeOrNull<Node3D>("FaceHighligth");
        if (hl != null)
        {
            hl.RotateY(Mathf.DegToRad(120));
        }
        
        var hlinstance = GetNodeOrNull<MeshInstance3D>("FaceHighligth/Mesh");
        if (hlinstance != null)
        {
            var hlmesh = hlinstance.Mesh as PrismMesh;
            if (hlmesh != null)
            {
                hlinstance.Position = new Vector3(
                    hlinstance.Position.X,
                    hlmesh.Size.Y / 6.0f,
                    hlinstance.Position.Z
                );
            }
        }
        
        // Tetrahedron is a quarter of a cube
        Mass = Mass / 4.0f;
    }
}