using Godot;
using SpaceShipsPvP.Network;

namespace SpaceShipsPvP.Entities;

/// <summary>
/// A physics body simulated on the server; its transform is broadcast to clients every physics tick.
/// </summary>
public abstract partial class SpaceBody : RigidBody2D
{
	public long idPeer;
	private Vector2? pendingTeleport;

	/// <summary>
	/// Moves the body on the next physics step; setting Position directly is unreliable for a RigidBody2D.
	/// </summary>
	public void Teleport(Vector2 position)
	{
		pendingTeleport = position;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (idPeer != 0)
		{
			Server.Instance.RPC(Server.Instance.UpdatePlayerTransform, idPeer, Position, RotationDegrees);
		}
	}

	public override void _IntegrateForces(PhysicsDirectBodyState2D state)
	{
		if (pendingTeleport is Vector2 position)
		{
			state.Transform = new Transform2D(0, position);
			state.LinearVelocity = Vector2.Zero;
			state.AngularVelocity = 0;
			pendingTeleport = null;
		}
	}
}
