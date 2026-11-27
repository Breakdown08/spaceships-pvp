using Godot;
using System;
using SpaceShipsPvP.Entities;

namespace SpaceShipsPvP.Ships;

[GlobalClass]
public partial class BaseSpaceShip : SpaceBody
{
	[Signal]
	public delegate void EngineThrustChangedEventHandler();
	private EngineThrustEnum _engineThrust = EngineThrustEnum.IDLE;
	public EngineThrustEnum EngineThrust { get { return _engineThrust; } set { _engineThrust = value; EmitSignal(SignalName.EngineThrustChanged); } }
	[Signal]
	public delegate void YawChangedEventHandler();
	private YawEnum _yaw = YawEnum.IDLE;
	public YawEnum Yaw { get { return _yaw; } set { _yaw = value; EmitSignal(SignalName.YawChanged); } }
}
