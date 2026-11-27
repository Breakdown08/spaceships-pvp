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

	/// <summary>
	/// Input held by the player; the last value received from the client, applied every physics tick.
	/// </summary>
	public EngineThrustEnum EngineThrust { get; set; } = EngineThrustEnum.IDLE;
	public YawEnum Yaw { get; set; } = YawEnum.IDLE;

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
