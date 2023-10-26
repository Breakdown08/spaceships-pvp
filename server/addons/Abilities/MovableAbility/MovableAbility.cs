using Godot;
using System;
using SpaceShipsServer.Server;

[GlobalClass]
public partial class MovableAbility : BaseAbility
{
	[Export]
	double engineSpeed = 200;
	[Export]
	double rotationSpeed = 700;

	public override void _Ready()
	{
		if (Body != null)
		{
			Body.EngineThrustChanged += OnEngineThrustChanged;
			Body.YawChanged += OnYawChanged;
		}
	}

	private void OnYawChanged()
	{
		if (IsActive)
		{
			Body.ApplyTorqueImpulse((float)rotationSpeed * (int)Body.Yaw);
		}
		
	}
	
	private void OnEngineThrustChanged()
	{
		if (IsActive)
		{
			Body.ApplyForce(Body.Transform.Y * (int)Body.EngineThrust * (float)engineSpeed * (float)PlayerService.Instance.Delta);
		}
	}
}
