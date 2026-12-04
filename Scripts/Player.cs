using Godot;
using System;

public partial class Player : CharacterBody3D
{
    private float MaxSpeed = 35f;
    private float Acceleration = 30f;
    private float Friction = 45f;

    private Node3D Head;
    private Camera3D Cam;
    private RayCast3D InteractionRay;



    public override void _Ready()
    {
        Head = GetNode<Node3D>("Head");
        Cam = GetNode<Camera3D>("Head/Camera3D");
        InteractionRay = GetNode<RayCast3D>("Head/Camera3D/RayCast3D");

        Input.MouseMode = Input.MouseModeEnum.Captured;
        
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        HandleMovement();


        Velocity = velocity;
        MoveAndSlide();
    }

    public void


}
