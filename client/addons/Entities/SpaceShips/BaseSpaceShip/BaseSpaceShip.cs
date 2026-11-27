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
		if (IsLocal && !Server.Instance.IsBot && Input.IsActionJustPressed("ui_accept"))
		{
			CombatService.Instance.RequestFire();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Position = Position.Lerp(positionOnServer, (float)delta * InterpolationSpeed);
		if (!IsLocal)
		{
			return;
		}
		// Input goes out once per physics tick, not per rendered frame, so its rate does not depend on FPS.
		if (Server.Instance.IsBot)
		{
			bot.Fly(this, delta);
		}
		else
		{
			SendHeldInput();
		}
	}

	/// <summary>
	/// Sends the held state every tick, IDLE included, so the server always knows when a key is released.
	/// </summary>
	private void SendHeldInput()
	{
		EngineThrustEnum thrust = EngineThrustEnum.IDLE;
		if (Input.IsActionPressed("ui_up"))
		{
			thrust = EngineThrustEnum.DIRECT;
		}
		else if (Input.IsActionPressed("ui_down"))
		{
			thrust = EngineThrustEnum.REVERSE;
		}
		YawEnum yaw = YawEnum.IDLE;
		if (Input.IsActionPressed("ui_left"))
		{
			yaw = YawEnum.LEFT;
		}
		else if (Input.IsActionPressed("ui_right"))
		{
			yaw = YawEnum.RIGHT;
		}
		Server.Instance.RPCId(1, Server.Instance.SetPlayerShipEngineThrust, (int)thrust);
		Server.Instance.RPCId(1, Server.Instance.SetPlayerShipYaw, (int)yaw);
	}
}
