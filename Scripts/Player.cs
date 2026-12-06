using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export] Control buttons;
	[Export] Node3D WalkSound;
	private float trauma = 0f;
	private float traumaDecay = 2.5f;
	private float maxOffset = 0.08f;

	private float MaxSpeed = 4.0f;
	private float Acceleration = 25.0f;
	private float Friction = 35.0f;

	private float BaseSens = 3.0f;
	private float DragSens = 0.5f;

	private float Sens;

	private Node3D Head;
	private Camera3D Cam;
	public RayCast3D InteractionRay;

	private IInteractable CurrTarget;
	private IInteractable ActiveTarget;


	private FastNoiseLite noise = new FastNoiseLite();
	private float noiseTime = 0f;

	public bool start = false;

	public override void _Ready()
	{
		Head = GetNode<Node3D>("Head");
		Cam = GetNode<Camera3D>("Head/Camera3D");
		InteractionRay = GetNode<RayCast3D>("Head/Camera3D/RayCast3D");

		noise.Seed = (int)GD.Randi();
		noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;

		Sens = BaseSens;
		Input.MouseMode = Input.MouseModeEnum.Captured;

	}

	public override void _PhysicsProcess(double delta)
	{
		if (!start)
		{
			return;
		}
		Vector3 velocity = Velocity;

		HandleMovement(ref velocity, delta);
		handleInteract();
		UpdateCameraShake((float)delta);

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion && start)
		{
			InputEventMouseMotion motion = @event as InputEventMouseMotion;
			if (ActiveTarget != null)
			{
				Sens = DragSens;
				ActiveTarget.OnMouseDrag(motion.Relative);

			}
			Rotation = new Vector3(Rotation.X, Rotation.Y - motion.Relative.X / 1000 * Sens, Rotation.Z);
			Head.Rotation = new Vector3(Mathf.Clamp(Head.Rotation.X - motion.Relative.Y / 1000 * Sens, Mathf.DegToRad(-85), Mathf.DegToRad(85)), Head.Rotation.Y, Head.Rotation.Z);
		}
	}

	public void AddShake(float amount)
	{
		trauma = Mathf.Clamp(trauma + amount, 0f, 1f);

	}

	private void UpdateCameraShake(float dt)
	{
		if (trauma > 0f)
		{
			trauma = Mathf.Max(0f, trauma - traumaDecay * dt);
			float shake = trauma * trauma;

			Cam.HOffset = (float)GD.RandRange(-1.0, 1.0) * maxOffset * shake;
			Cam.VOffset = (float)GD.RandRange(-1.0, 1.0) * maxOffset * shake;
		}
		else
		{
			Cam.HOffset = 0f;
			Cam.VOffset = 0f;
		}
	}

	private double _stepTimer = 0.0;
	private const double StepInterval = 0.42;

	private void HandleWalkSound(double delta, Vector3 direction)
	{
		bool isMovingOnFloor = direction.LengthSquared() > 0.001f;

		if (isMovingOnFloor)
			WalkSound.Call("play_loop", new Variant(), 1.0f, 0.05f);
		else
			WalkSound.Call("stop_loop", 0.12f);
	}

	public void HandleMovement(ref Vector3 velocity, double delta)
	{
		Vector2 inputDir = Input.GetVector("MoveLeft", "MoveRight", "MoveForward", "MoveBackward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		Vector3 horizontalVelocity = new Vector3(velocity.X, 0, velocity.Z);
		Vector3 targetVelocity = direction != Vector3.Zero ? direction * MaxSpeed : Vector3.Zero;
		float rate = direction != Vector3.Zero ? Acceleration : Friction;

		HandleWalkSound(delta, direction);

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
				buttons.Show();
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
			buttons.Hide();
			CurrTarget.SetHighlight(false);
			CurrTarget = null;
		}
	}

	public void Freeze()
	{
		start = false;
		WalkSound?.Call("stop_loop", 0.1f);

		if (ActiveTarget != null)
		{
			ActiveTarget.OnInteractEnd();
			ActiveTarget = null;
		}

		clearTarget();
	}
}


