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
	public EngineThrustEnum EngineThrust { get { return _engineThrust; } set { _engineThrust = value; EmitSignal(SignalName.EngineThrustChanged); } }
	private YawEnum _yaw = YawEnum.IDLE;
	public YawEnum Yaw { get { return _yaw; } set { _yaw = value; EmitSignal(SignalName.YawChanged); } }

	[Signal]
	public delegate void EngineThrustChangedEventHandler();
	[Signal]
	public delegate void YawChangedEventHandler();

	public override void _Ready()
	{
		EngineThrustChanged += OnEngineThrustChanged;
		YawChanged += OnYawChanged;
	}

	private void OnYawChanged()
	{
		ApplyTorqueImpulse((float)rotationSpeed * (int)Yaw);
	}

	private void OnEngineThrustChanged()
	{
		
	}

	public override void _Process(double delta)
	{

	}
}
