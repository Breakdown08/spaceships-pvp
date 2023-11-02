using Godot;
using System;
using SpaceShipsClient.Ship;
using SpaceShipsClient.Server;
using SpaceShipsClient.singletones.server;



[GlobalClass]
public partial class BaseSpaceShip : CharacterBody2D
{
	public long idPeer;
	Vector2 positionOnServer;
	public void UpdateTransform(Vector2 position, float rotationDegrees)
	{
		positionOnServer = position;
		RotationDegrees = rotationDegrees;
	}

	public override void _Process(double delta)
	{
		HandlePlayerActionMovement();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		
	}

	public void HandlePlayerActionMovement()
	{
		if (Input.IsActionPressed("ui_up"))
		{
			Server.Instance.RPC(Server.SetPlayerShipEngineThrust, (int)EngineThrustEnum.DIRECT);
		}
		if (Input.IsActionPressed("ui_down"))
		{
			Server.Instance.RPC(Server.SetPlayerShipEngineThrust, (int)EngineThrustEnum.REVERCE);
		}
		if (Input.IsActionPressed("ui_left"))
		{
			Server.Instance.RPC(Server.SetPlayerShipYaw, (int)YawEnum.LEFT);
		}
		if (Input.IsActionPressed("ui_right"))
		{
			Server.Instance.RPC(Server.SetPlayerShipYaw, (int)YawEnum.RIGHT);
		}
	}
}
