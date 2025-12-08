using Godot;
using System.Collections.Generic;

/// <summary>
/// Static body that contains the dice rolling area with colliders
/// </summary>
[GlobalClass]
public partial class RollerBox : StaticBody3D
{
    [Export]
    public float Height
    {
        get => _height;
        set
        {
            _height = value;
            ResizeChildren();
        }
    }
    private float _height = 16.0f;
    
    [Export]
    public float Width
    {
        get => _width;
        set
        {
            _width = value;
            ResizeChildren();
        }
    }
    private float _width = 10.0f;
    
    [Export]
    public float Depth
    {
        get => _depth;
        set
        {
            _depth = value;
            ResizeChildren();
        }
    }
    private float _depth = 6.0f;
    
    [Export]
    public bool Debug
    {
        get => _debug;
        set
        {
            _debug = value;
            if (!IsNodeReady()) return;
            
            if (_debug)
                AddDebugTokens();
            else
                RemoveDebugTokens();
        }
    }
    private bool _debug = false;
    
    [Export]
    public bool DebugCamera
    {
        get => _debugCamera;
        set
        {
            _debugCamera = value;
            var cam = GetNodeOrNull<Camera3D>("DebugCamera3D");
            if (cam != null)
                cam.Current = value;
        }
    }
    private bool _debugCamera = false;
    
    [Export(PropertyHint.Range, "0,2,0.05")]
    public float HeightZoomFactor { get; set; } = 0.5f;
    
    private Dictionary<string, CollisionShape3D> colliders = new();
    private List<MeshInstance3D> debugTokens = new();
    
    public override void _Ready()
    {
        CreateColliders();
        
        var cam = GetNodeOrNull<Camera3D>("DebugCamera3D");
        if (cam != null)
            cam.Current = _debugCamera;
            
        ResizeChildren();
        
        if (_debug)
            AddDebugTokens();
            
        GetViewport().SizeChanged += FocusCamera;
        FocusCamera();
    }
    
    public Vector3 Size()
    {
        var csgBox = GetNodeOrNull<CsgBox3D>("CSGBox3D");
        return csgBox?.Size ?? Vector3.Zero;
    }
    
    private Dictionary<string, float> Offsets()
    {
        return new Dictionary<string, float>
        {
            { "UP", _height / 2 },
            { "DOWN", _height / 2 },
            { "LEFT", _width / 2 },
            { "RIGHT", _width / 2 },
            { "FORWARD", _depth / 2 },
            { "BACK", _depth / 2 }
        };
    }
    
    private Dictionary<string, Vector3> Normals()
    {
        return new Dictionary<string, Vector3>
        {
            { "UP", Vector3.Up },
            { "DOWN", Vector3.Down },
            { "LEFT", Vector3.Left },
            { "RIGHT", Vector3.Right },
            { "FORWARD", Vector3.Forward },
            { "BACK", Vector3.Back }
        };
    }
    
    private void CreateColliders()
    {
        var normals = Normals();
        var offsets = Offsets();
        
        foreach (var direction in offsets.Keys)
        {
            var shape = new WorldBoundaryShape3D();
            var normal = normals[direction];
            var collider = new CollisionShape3D
            {
                Name = $"PlaneCollider{direction}",
                Shape = shape
            };
            
            shape.Plane = new Plane(normal);
            collider.Position = -normal * offsets[direction];
            
            colliders[direction] = collider;
            AddChild(collider);
        }
    }
    
    private void AdaptColliders()
    {
        var normals = Normals();
        var offsets = Offsets();
        
        foreach (var direction in offsets.Keys)
        {
            if (colliders.ContainsKey(direction))
            {
                var collider = colliders[direction];
                var normal = normals[direction];
                collider.Position = -normal * offsets[direction];
            }
        }
    }
    
    private void RemoveDebugTokens()
    {
        foreach (var token in debugTokens)
        {
            token.QueueFree();
        }
        debugTokens.Clear();
    }
    
    private void AddDebugTokens()
    {
        RemoveDebugTokens();
        
        foreach (var collider in colliders.Values)
        {
            var token = new MeshInstance3D
            {
                Mesh = new CylinderMesh()
            };
            debugTokens.Add(token);
            collider.AddChild(token);
        }
    }
    
    private void ResizeChildren()
    {
        if (!IsNodeReady()) return;
        
        Position = Vector3.Up * _height / 2;
        
        var csgBox = GetNodeOrNull<CsgBox3D>("CSGBox3D");
        if (csgBox != null)
        {
            csgBox.Size = new Vector3(_width, _height, _depth);
        }
        
        AdaptColliders();
        FocusCamera();
    }
    
    private void FocusCamera()
    {
        var viewport = GetViewport();
        if (viewport == null) return;
        
        var viewportSize = viewport.GetVisibleRect().Size;
        var boxSize = Size();
        
        // Use a multiplicative margin for better scaling. 1.1f gives a 10% margin.
        const float marginFactor = 1.1f;
        float floorHeight = boxSize.Z * marginFactor;
        float floorWidth = boxSize.X * marginFactor;
        float floorAspect = floorWidth / floorHeight;
        
        var camera = GetNodeOrNull<Camera3D>("OverCamera");
        if (camera == null) return;
        
        bool isViewportLandscape = viewportSize.Aspect() >= 1.0f;
        bool isFloorLandscape = floorAspect >= 1.0f;
        bool tiltCamera = isFloorLandscape != isViewportLandscape;
        
        camera.RotationDegrees = new Vector3(
            camera.RotationDegrees.X,
            tiltCamera ? -90 : 0,
            camera.RotationDegrees.Z
        );
        
        if (tiltCamera)
        {
            (floorWidth, floorHeight) = (floorHeight, floorWidth);
            floorAspect = floorWidth / floorHeight;
        }
        
        // Determine which dimension of the floor dictates the camera view
        bool widerViewport = viewportSize.Aspect() > floorAspect;
        float dimensionToAdapt = widerViewport ? floorHeight : floorWidth;

        // Define a base distance from which to calculate a stable FOV.
        // This makes the FOV dependent on floor size, but not height.
        const float baseDistanceFactor = 1.0f;
        float baseCameraToFloor = dimensionToAdapt * baseDistanceFactor;
        camera.Fov = Mathf.RadToDeg(Mathf.Atan2(dimensionToAdapt / 2f, baseCameraToFloor)) * 2f;

        // Calculate the total distance by adding a factor of the box's height.
        // This moves the camera further away as the box gets taller, creating a zoom-out effect.
        float totalCameraToFloor = baseCameraToFloor + (boxSize.Y * HeightZoomFactor);

        // Set the camera's vertical position to achieve this total distance.
        // cameraToFloor = camera.Position.Y + boxSize.Y / 2
        camera.Position = new Vector3(
            camera.Position.X,
            totalCameraToFloor - (boxSize.Y / 2f),
            camera.Position.Z
        );
        
        camera.KeepAspect = widerViewport ? 
            Camera3D.KeepAspectEnum.Height : 
            Camera3D.KeepAspectEnum.Width;
    }
}