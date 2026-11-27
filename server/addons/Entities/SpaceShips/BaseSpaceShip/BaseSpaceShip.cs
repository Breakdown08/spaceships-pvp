using Godot;
using System;
using SpaceShipsPvP.Entities;

namespace SpaceShipsPvP.Ships;

[GlobalClass]
public partial class BaseSpaceShip : SpaceBody
{
	[Export]
	public int MaxHealth { get; set; } = 100;
	public int Health { get; private set; }

	[Signal]
	public delegate void EngineThrustChangedEventHandler();
	private EngineThrustEnum _engineThrust = EngineThrustEnum.IDLE;
	public EngineThrustEnum EngineThrust { get { return _engineThrust; } set { _engineThrust = value; EmitSignal(SignalName.EngineThrustChanged); } }

	[Signal]
	public delegate void YawChangedEventHandler();
	private YawEnum _yaw = YawEnum.IDLE;
	public YawEnum Yaw { get { return _yaw; } set { _yaw = value; EmitSignal(SignalName.YawChanged); } }

	public override void _Ready()
	{
		Health = MaxHealth;
	}

	/// <summary>
	/// Returns true when the ship is destroyed by this damage.
	/// </summary>
	public bool ApplyDamage(int damage)
	{
		Health = Math.Max(0, Health - damage);
		return Health == 0;
	}

	public void RestoreHealth()
	{
		Health = MaxHealth;
	}
}
