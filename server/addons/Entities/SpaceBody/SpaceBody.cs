using Godot;
using System;
using SpaceShipsServer.Server;
using SpaceShipsServer.singletones.server;

public abstract partial class SpaceBody : RigidBody2D
{
	public long idPeer;

	public override void _PhysicsProcess(double delta)
	{
		if (idPeer != 0)
		{
			//Server.Instance.Rpc(nameof(Server.Instance.UpdatePlayerTransform),
			//	idPeer, Position, RotationDegrees);
			Server.Instance.RPC(Server.UpdatePlayerTransform, idPeer, Position, RotationDegrees);
			//GD.Print(LinearVelocity);
		}
	}

	public override void _IntegrateForces(PhysicsDirectBodyState2D state)
	{

	}
}
