using Godot;
using SpaceShipsPvP.Network;

namespace SpaceShipsPvP.Ships;

/// <summary>
/// Client view of a ship. Its transform comes from the server and is smoothed;
/// only the local player's ship sends input and owns the camera.
/// </summary>
[GlobalClass]
public partial class BaseSpaceShip : CharacterBody2D
{
	[Export]
	public float InterpolationSpeed { get; set; } = 15f;
	[Export]
	public int MaxHealth { get; set; } = 100;

	public long idPeer;
	public bool IsLocal { get; private set; }
	public int Health { get; private set; }
	private Vector2 positionOnServer;
	private Camera2D camera;
	private ProgressBar healthBar;
	private readonly BotPilot bot = new BotPilot();

	/// <summary>
	/// Called before the ship enters the tree.
	/// </summary>
	public void Init(long idPeer, bool isLocal)
	{
		this.idPeer = idPeer;
		IsLocal = isLocal;
	}

	public override void _Ready()
	{
		Health = MaxHealth;
		camera = GetNode<Camera2D>("Camera2D");
		camera.Enabled = IsLocal;
		if (IsLocal)
		{
			camera.MakeCurrent();
		}
		healthBar = GetNode<ProgressBar>("HealthBar");
		healthBar.TopLevel = true;
		healthBar.MaxValue = MaxHealth;
		healthBar.Value = Health;
	}

	public void UpdateTransform(Vector2 position, float rotationDegrees)
	{
		positionOnServer = position;
		RotationDegrees = rotationDegrees;
	}

	/// <summary>
	/// Jumps to the position without smoothing: spawn and respawn.
	/// </summary>
	public void Snap(Vector2 position)
	{
		positionOnServer = position;
		GlobalPosition = position;
	}

	public void SetHealth(int health)
	{
		Health = health;
		healthBar.Value = health;
	}

	public override void _Process(double delta)
	{
		healthBar.GlobalPosition = GlobalPosition + new Vector2(-healthBar.Size.X / 2, -48);
		if (!IsLocal)
		{
			return;
		}
		if (Server.Instance.IsBot)
		{
			bot.Fly(this, delta);
		}
		else
		{
			HandlePlayerInput();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Position = Position.Lerp(positionOnServer, (float)delta * InterpolationSpeed);
	}

	public void HandlePlayerInput()
	{
		if (Input.IsActionPressed("ui_up"))
		{
			Server.Instance.RPCId(1, Server.Instance.SetPlayerShipEngineThrust, (int)EngineThrustEnum.DIRECT);
		}
		if (Input.IsActionPressed("ui_down"))
		{
			Server.Instance.RPCId(1, Server.Instance.SetPlayerShipEngineThrust, (int)EngineThrustEnum.REVERSE);
		}
		if (Input.IsActionPressed("ui_left"))
		{
			Server.Instance.RPCId(1, Server.Instance.SetPlayerShipYaw, (int)YawEnum.LEFT);
		}
		if (Input.IsActionPressed("ui_right"))
		{
			Server.Instance.RPCId(1, Server.Instance.SetPlayerShipYaw, (int)YawEnum.RIGHT);
		}
		if (Input.IsActionJustPressed("ui_accept"))
		{
			CombatService.Instance.RequestFire();
		}
	}
}
