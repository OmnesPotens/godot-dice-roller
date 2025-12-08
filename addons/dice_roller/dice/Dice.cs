using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Base class for all dice types
/// </summary>
[GlobalClass]
public partial class Dice : RigidBody3D
{
    [Export] public Color DiceColor { get; set; } = Colors.Brown;
    
    public Vector3 OriginalPosition { get; private set; }
    
    protected Dictionary<int, Vector3> sides = new();
    protected Dictionary<int, Vector3> highlightOrientation = new();
    
    public const float DiceSize = 2.0f;
    public const float DiceDensity = 10.0f;
    public const float AngularVelocityThreshold = 10.0f;
    public const float LinearVelocityThreshold = 0.2f * DiceSize;
    public const float MountedElevation = 0.8f * DiceSize;
    public const float FaceAngle = 90.0f;
    
    protected float MaxTilt()
    {
        return Mathf.Cos(Mathf.DegToRad(FaceAngle / sides.Count));
    }
    
    public bool Rolling { get; private set; }
    private float rollTime = 0.0f;
    
    [Signal]
    public delegate void RollFinishedEventHandler(int value);
    
    protected CollisionShape3D collider;
    protected Node3D highlightFace;
    protected MeshInstance3D mesh;
    
    public override void _Ready()
    {
        ContinuousCd = false;
        CanSleep = true;
        FreezeMode = FreezeModeEnum.Static;
        GravityScale = 10.0f;
        
        var physicsMaterial = new PhysicsMaterial
        {
            Absorbent = true,
            Bounce = 0.1f
        };
        PhysicsMaterialOverride = physicsMaterial;
        
        collider = GetNode<CollisionShape3D>("Collider");
        highlightFace = GetNode<Node3D>("FaceHighligth");
        mesh = GetNode<MeshInstance3D>("DiceMesh");
        
        OriginalPosition = Position;
        
        // Duplicate material to avoid affecting other instances
        var material = (StandardMaterial3D)mesh.MaterialOverride;
        if (material != null)
        {
            mesh.MaterialOverride = (StandardMaterial3D)material.Duplicate();
            ((StandardMaterial3D)mesh.MaterialOverride).AlbedoColor = DiceColor;
        }
        
        AdjustToSize();
        Stop();
    }
    
    protected virtual void AdjustToSize()
    {
        Mass = DiceDensity * Mathf.Pow(DiceSize, 3);
        if (collider?.Shape != null)
        {
            collider.Shape.Margin = DiceSize * 0.1f;
        }
    }

    public void UpdateOriginalPosition(Vector3 newPosition)
    {
        OriginalPosition = newPosition;
    }
    
    public void Stop()
    {
        Dehighlight();
        Freeze = true;
        Sleeping = true;
        Position = OriginalPosition;
        Position = new Vector3(Position.X, 5 * DiceSize, Position.Z);
        Rotation = GD.Randf() * 2 * Mathf.Pi * Vector3.One;
        LinearVelocity = Vector3.Zero;
        AngularVelocity = Vector3.Zero;
    }
    
    public void Roll()
    {
        if (Position.Y < DiceSize * 2)
            Stop();
            
        Dehighlight();
        LinearVelocity = new Vector3(-DiceSize, 0, -DiceSize);
        AngularVelocity = Vector3.Zero;
        Freeze = false;
        Sleeping = false;
        rollTime = 0;
        Rolling = true;
        
        ApplyTorqueImpulse(Mass * Mathf.Tau * new Vector3(
            (float)GD.RandRange(-1.0, 1.0),
            0,
            (float)GD.RandRange(-1.0, 1.0)
        ));
        
        ApplyImpulse(Mass * new Vector3(
            (float)GD.RandRange(-1.0, 1.0),
            0,
            (float)GD.RandRange(-1.0, 1.0)
        ));
    }
    
    private void Shake(string reason)
    {
        ApplyImpulse(
            Mass * 10.0f * Vector3.Up,
            DiceSize * new Vector3(
                (float)GD.RandRange(-1, 1),
                (float)GD.RandRange(-1, 1),
                (float)GD.RandRange(-1, 1)
            )
        );
    }
    
    public override void _Process(double delta)
    {
        if (!Rolling) return;
        
        rollTime += (float)delta;
        
        if (Freeze) return;
        
        if (LinearVelocity.Length() > LinearVelocityThreshold)
            return;
            
        if (AngularVelocity.Length() > AngularVelocityThreshold)
            return;
            
        if (Position.Y > MountedElevation)
        {
            Shake("mounted");
            return;
        }
        
        var side = UpperSide();
        if (side == null)
        {
            Shake("tilted");
            return;
        }
        
        Freeze = true;
        Sleeping = true;
        ShowFace(side.Value);
    }
    
    protected int? UpperSide()
    {
        float highestY = float.NegativeInfinity;
        int? highestSide = null;
        
        foreach (var kvp in sides)
        {
            float y = ToGlobal(kvp.Value).Y;
            if (y < highestY) continue;
            highestY = y;
            highestSide = kvp.Key;
        }
        
        if (highestSide == null) return null;
        
        if (highestY - GlobalPosition.Y < MaxTilt())
            return null;
            
        return highestSide;
    }
    
    protected Transform3D FaceUpTransform(int value)
    {
        var faceNormal = (ToGlobal(sides[value]) - GlobalPosition).Normalized();
        var cross = faceNormal.Cross(Vector3.Up).Normalized();
        var angle = faceNormal.AngleTo(Vector3.Up);
        var rotated = Transform;
        
        if (cross.LengthSquared() < 0.1f)
            cross = Vector3.Forward;
            
        rotated.Basis = rotated.Basis.Rotated(cross.Normalized(), angle);
        return rotated;
    }
    
    public async void ShowFace(int value)
    {
        Dehighlight();
        Rolling = true;
        const float showFaceAnimationTime = 0.3f;
        
        var rotated = FaceUpTransform(value);
        var tween = CreateTween();
        tween.TweenProperty(this, "transform", rotated, showFaceAnimationTime);
        await ToSignal(tween, Tween.SignalName.Finished);
        
        Rolling = false;
        Highlight();
        EmitSignal(SignalName.RollFinished, value);
    }
    
    protected void Highlight()
    {
        var side = UpperSide();
        if (side == null) return;
        
        var sideOrientation = sides[side.Value].Normalized();
        var perpendicularDirection = ToGlobal(highlightOrientation[side.Value]) - ToGlobal(Vector3.Zero);
        highlightFace.LookAt(ToGlobal(sides[side.Value]), perpendicularDirection);
        highlightFace.Visible = true;
    }
    
    protected void Dehighlight()
    {
        highlightFace.Visible = false;
    }
}