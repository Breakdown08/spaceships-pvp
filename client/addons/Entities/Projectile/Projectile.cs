using Godot;

namespace SpaceShipsPvP.Entities;

/// <summary>
/// Client-side projectile: flies on its own between the server's spawn and despawn messages.
/// </summary>
public partial class Projectile : Node2D
{
	[Export]
	public double MaxLifetime { get; set; } = 5.0;
	private Vector2 velocity;
	private double age;

	public void Setup(Vector2 velocity)
	{
		this.velocity = velocity;
		Rotation = velocity.Angle() + Mathf.Pi / 2;
	}

	public override void _Process(double delta)
	{
		GlobalPosition += velocity * (float)delta;
		age += delta;
		if (age > MaxLifetime)
		{
			QueueFree();
		}
	}
}
