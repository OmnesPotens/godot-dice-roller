using Godot;
using System;

/// <summary>
/// Ten-sided dice
/// </summary>
[GlobalClass]
public partial class D10Dice : Dice
{
    private const float FaceElevationRadians = 50.0f * Mathf.Pi / 180.0f;
    
    public static Texture2D Icon()
    {
        return GD.Load<Texture2D>("res://addons/dice_roller/dice/d10_dice/d10_dice.svg");
    }
    
    public static PackedScene Scene()
    {
        return GD.Load<PackedScene>("res://addons/dice_roller/dice/d10_dice/d10_dice.tscn");
    }
    
    protected Vector3 FaceOrientation(int sector)
    {
        float azimuth = sector * Mathf.Tau / 5.0f;
        float elevation = Mathf.DegToRad(39.0f);
        return new Vector3(
            Mathf.Cos(elevation) * Mathf.Sin(azimuth),
            Mathf.Sin(elevation),
            Mathf.Cos(elevation) * Mathf.Cos(azimuth)
        );
    }
    
    protected virtual void GenerateFaces()
    {
        sides = new()
        {
            { 5, FaceOrientation(2) },
            { 3, FaceOrientation(1) },
            { 7, FaceOrientation(0) },
            { 1, FaceOrientation(-1) },
            { 9, FaceOrientation(-2) },
            { 4, -FaceOrientation(2) },
            { 6, -FaceOrientation(1) },
            { 2, -FaceOrientation(0) },
            { 8, -FaceOrientation(-1) },
            { 0, -FaceOrientation(-2) }
        };
    }
    
    public D10Dice()
    {
        GenerateFaces();
        highlightOrientation = new();
        foreach (var kvp in sides)
        {
            highlightOrientation[kvp.Key] = Vector3.Up * Mathf.Sign(kvp.Value.Y);
        }
    }
    
    public override void _Ready()
    {
        base._Ready();
        BuildHighlight();
        Mass = Mass / 4.0f; // Tetrahedron is a quarter of a cube
    }
    
    protected virtual void BuildHighlight()
    {
        var hl = GetNodeOrNull<Node3D>("FaceHighligth");
        if (hl == null) return;
        
        var hlinstance = GetNodeOrNull<MeshInstance3D>("FaceHighligth/Mesh");
        if (hlinstance == null) return;
        
        var mesh = hlinstance.Mesh as ArrayMesh;
        if (mesh == null)
        {
            mesh = new ArrayMesh();
            hlinstance.Mesh = mesh;
        }
        
        var primitive = new Godot.Collections.Array();
        primitive.Resize((int)Mesh.ArrayType.Max);
        
        float d = -0.18f;
        float n = 1.0f;
        float m = -0.78f;
        float s = -1.18f;
        float w = 0.8f;
        float texFact = 0.15f;
        
        var vertices = new Vector3[]
        {
            new Vector3(0.0f, n, d),
            new Vector3(w, m, d),
            new Vector3(-w, m, d),
            new Vector3(0.0f, s, d)
        };
        
        var uvs = new Vector2[]
        {
            texFact * new Vector2(0.0f, n),
            texFact * new Vector2(w, m),
            texFact * new Vector2(-w, m),
            texFact * new Vector2(0.0f, s)
        };
        
        var indices = new int[] { 1, 0, 3, 2 };
        
        var normals = new Vector3[]
        {
            new Vector3(0, 0, -1),
            new Vector3(0, 0, -1),
            new Vector3(0, 0, -1),
            new Vector3(0, 0, -1)
        };
        
        primitive[(int)Mesh.ArrayType.Vertex] = vertices;
        primitive[(int)Mesh.ArrayType.TexUV] = uvs;
        primitive[(int)Mesh.ArrayType.Index] = indices;
        primitive[(int)Mesh.ArrayType.Normal] = normals;
        
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.TriangleStrip, primitive);
    }
}