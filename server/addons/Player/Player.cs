using Godot;
using System;
using SpaceShipsServer.Ship;

public partial class Player : RigidBody2D
{
	[Export]
	double engineSpeed = 200;
	[Export]
	double rotationSpeed = 700;

	private EngineThrustEnum _engineThrust = EngineThrustEnum.IDLE;
	public EngineThrustEnum EngineThrust 
	{ 
		get { return _engineThrust; } 
		set { 
				_engineThrust = value;
				EmitSignal(SignalName.EngineThrustChanged);
        } 
	}
	private YawEnum _yaw;
	public YawEnum Yaw { get; set; } = YawEnum.IDLE;

    [Signal]
    public delegate void EngineThrustChangedEventHandler();
    [Signal]
    public delegate void YawChangedEventHandler();

    public override void _Ready()
	{
		EngineThrustChanged += OnEngineThrustChanged;
	}

    private void OnEngineThrustChanged()
    {
        
    }

    public void TurnToTheSide(YawEnum side)
	{
        EngineYaw = side;
	}

	public void HandlePlayerActionMovement(double delta)
	{
		if (engineYaw == (int)YawEnum.LEFT)
		{
			//ApplyTorqueImpulse(-rotationSpeed * delta);
		}
		if (engineYaw == (int)YawEnum.RIGHT)
		{
			//ApplyTorqueImpulse(rotationSpeed * delta);
		}
	}

	public override void _Process(double delta)
	{
		HandlePlayerActionMovement(delta);
	}
}
