using Godot;
using System;
using SpaceShipsServer.Server;
using SpaceShipsServer.singletones.server;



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

	Vector2 Lerp(Vector2 firstVector, Vector2 secondVector, float by)
	{
		float retX = Mathf.Lerp(firstVector[0], secondVector[0], by);
		float retY = Mathf.Lerp(firstVector[1], secondVector[1], by);
		return new Vector2(retX, retY);
	}

	public override void _PhysicsProcess(double delta)
	{
		Position = Lerp(Position, positionOnServer, (float)delta * 15);
	}

	public void HandlePlayerActionMovement()
	{
		if (Input.IsActionPressed("ui_up"))
		{
			Server.Instance.RPC(Server.Instance.SetPlayerShipEngineThrust, (int)EngineThrustEnum.DIRECT);
		}
		if (Input.IsActionPressed("ui_down"))
		{
			Server.Instance.RPC(Server.Instance.SetPlayerShipEngineThrust, (int)EngineThrustEnum.REVERCE);
		}
		if (Input.IsActionPressed("ui_left"))
		{
			Server.Instance.RPC(Server.Instance.SetPlayerShipYaw, (int)YawEnum.LEFT);
		}
		if (Input.IsActionPressed("ui_right"))
		{
			Server.Instance.RPC(Server.Instance.SetPlayerShipYaw, (int)YawEnum.RIGHT);
		}
	}
}
