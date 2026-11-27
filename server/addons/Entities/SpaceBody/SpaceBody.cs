using Godot;
using System;
using SpaceShipsPvP.Network;

namespace SpaceShipsPvP.Entities;

public abstract partial class SpaceBody : RigidBody2D
{
	public long idPeer;

	public override void _PhysicsProcess(double delta)
	{
		if (idPeer != 0)
		{
			Server.Instance.RPC(Server.Instance.UpdatePlayerTransform, idPeer, Position, RotationDegrees);
			//GD.Print(LinearVelocity);
		}
	}

	public override void _IntegrateForces(PhysicsDirectBodyState2D state)
	{

	}
}
