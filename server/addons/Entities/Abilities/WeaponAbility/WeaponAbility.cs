using Godot;
using SpaceShipsPvP.Network;

namespace SpaceShipsPvP.Abilities;

/// <summary>
/// Fires a projectile forward; all numbers are tuned by the designer in the inspector.
/// </summary>
[GlobalClass]
public partial class WeaponAbility : BaseAbility
{
	[Export]
	public double Cooldown { get; set; } = 0.4;
	[Export]
	public float ProjectileSpeed { get; set; } = 400f;
	[Export]
	public int Damage { get; set; } = 25;
	[Export]
	public double ProjectileLifetime { get; set; } = 2.0;
	[Export]
	public float MuzzleOffset { get; set; } = 40f;

	private double sinceLastShot = double.MaxValue;

	public override void _Process(double delta)
	{
		sinceLastShot += delta;
		base._Process(delta);
	}

	public override void _Perform()
	{
		if (sinceLastShot < Cooldown)
		{
			return;
		}
		sinceLastShot = 0;
		Vector2 forward = -Body.GlobalTransform.Y.Normalized();
		CombatService.Instance.Fire(Body, Body.GlobalPosition + forward * MuzzleOffset, forward * ProjectileSpeed, Damage, ProjectileLifetime);
	}
}
