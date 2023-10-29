using Godot;
using System;
using SpaceShipsServer.Ship;
using SpaceShipsServer.Server;

[GlobalClass]
public partial class BaseSpaceShip : RigidBody2D
{
	public long idPeer;
	[Signal]
	public delegate void EngineThrustChangedEventHandler();
	private EngineThrustEnum _engineThrust = EngineThrustEnum.IDLE;
	public EngineThrustEnum EngineThrust { get { return _engineThrust; } set { _engineThrust = value; EmitSignal(SignalName.EngineThrustChanged); } }
	[Signal]
	public delegate void YawChangedEventHandler();
	private YawEnum _yaw = YawEnum.IDLE;
	public YawEnum Yaw { get { return _yaw; } set { _yaw = value; EmitSignal(SignalName.YawChanged); } }

	public override void _Process(double delta)
	{

	}

	public override void _PhysicsProcess(double delta)
	{
		if (idPeer != 0)
		{
			Server.Instance.Rpc(nameof(Server.Instance.UpdatePlayerTransform),
				idPeer, Position, RotationDegrees);
			//GD.Print(LinearVelocity);
		}
	}

	public override void _IntegrateForces(PhysicsDirectBodyState2D state)
	{

	}
}
