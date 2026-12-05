using Godot;
using System;

public partial class Player : CharacterBody3D
{
    private float MaxSpeed = 4.0f;
    private float Acceleration = 25.0f;
    private float Friction = 35.0f;

    private float BaseSens = 3.0f;
	private float DragSens = 0.5f;

	private float Sens ;

    private Node3D Head;
    private Camera3D Cam;
    private RayCast3D InteractionRay;

    private IInteractable CurrTarget;
	private IInteractable ActiveTarget;



    public override void _Ready()
    {
        Head = GetNode<Node3D>("Head");
        Cam = GetNode<Camera3D>("Head/Camera3D");
        InteractionRay = GetNode<RayCast3D>("Head/Camera3D/RayCast3D");

		Sens = BaseSens;
        Input.MouseMode = Input.MouseModeEnum.Captured;
        
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        HandleMovement(ref velocity , delta);
		handleInteract();

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion)
        {
            InputEventMouseMotion motion = @event as InputEventMouseMotion;
			if(ActiveTarget != null)
			{
				Sens = DragSens;
				ActiveTarget.OnMouseDrag(motion.Relative);
				
			}
            Rotation = new Vector3(Rotation.X,Rotation.Y - motion.Relative.X / 1000 * Sens , Rotation.Z);
			Head.Rotation = new Vector3(Mathf.Clamp(Head.Rotation.X - motion.Relative.Y / 1000 * Sens,Mathf.DegToRad(-85) ,Mathf.DegToRad(85)) , Head.Rotation.Y , Head.Rotation.Z);
		}
        }
    


    public void HandleMovement(ref Vector3 velocity , double delta)
    {
        Vector2 inputDir = Input.GetVector("MoveLeft", "MoveRight", "MoveForward", "MoveBackward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		Vector3 horizontalVelocity = new Vector3(velocity.X, 0, velocity.Z);
		Vector3 targetVelocity = direction != Vector3.Zero ? direction * MaxSpeed : Vector3.Zero;
		float rate = direction != Vector3.Zero ? Acceleration : Friction;

		horizontalVelocity = horizontalVelocity.MoveToward(targetVelocity, rate * (float)delta);
		velocity.X = horizontalVelocity.X;
		velocity.Z = horizontalVelocity.Z;

    }
    private void handleInteract()
	{
		if (Input.IsActionJustReleased("Use") && ActiveTarget != null)
			{
				Sens = BaseSens;
				ActiveTarget.OnInteractEnd();
				ActiveTarget = null;
			}


		if (InteractionRay.IsColliding())
		{
			

			GodotObject colider = InteractionRay.GetCollider();
			if (colider is IInteractable target)
			{
				
				if (CurrTarget != target)
				{
					clearTarget();
					CurrTarget = target;
					CurrTarget.SetHighlight(true);
				}
				if (Input.IsActionJustPressed("Use"))
				{
					ActiveTarget = CurrTarget;
					ActiveTarget.OnInteractStart(this);
				}
				return;
			}
		}
		clearTarget();
	}
    private void clearTarget()
	{
		if (CurrTarget != null)
		{
			CurrTarget.SetHighlight(false);
			CurrTarget=null;
		}
	}
}


