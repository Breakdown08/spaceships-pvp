using Godot;
using SpaceShipsPvP.Network;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Entities;

/// <summary>
/// Server-side projectile: flies straight and reports the first body it touches.
/// </summary>
public partial class Projectile : Area2D
{
	public long Id { get; private set; }
	public long OwnerPeer { get; private set; }
	public int Damage { get; private set; }
	private Vector2 velocity;
	private double lifetime;

	public void Setup(long id, long ownerPeer, Vector2 velocity, int damage, double lifetime)
	{
		Id = id;
		OwnerPeer = ownerPeer;
		Damage = damage;
		this.velocity = velocity;
		this.lifetime = lifetime;
	}

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		GlobalPosition += velocity * (float)delta;
		lifetime -= delta;
		if (lifetime <= 0)
		{
			CombatService.Instance.OnProjectileExpired(this);
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is BaseSpaceShip ship && ship.idPeer == OwnerPeer)
		{
			return;
		}
		CombatService.Instance.OnProjectileHit(this, body);
	}
}
