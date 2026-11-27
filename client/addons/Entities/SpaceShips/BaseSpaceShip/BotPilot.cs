using Godot;
using System.Linq;
using SpaceShipsPvP.Network;

namespace SpaceShipsPvP.Ships;

/// <summary>
/// Test pilot (--bot), called every physics tick: turns to the nearest enemy and fires through the same RPCs as a player.
/// It only sends input; the server still simulates and judges every shot.
/// </summary>
public class BotPilot
{
	private const float AIM_TOLERANCE = 0.15f;
	private const float ANGULAR_DAMPING = 0.25f;
	private const double FIRE_INTERVAL = 0.5;
	private float previousRotation;
	private double sinceLastShot;

	public void Fly(BaseSpaceShip ship, double delta)
	{
		sinceLastShot += delta;
		float angularVelocity = Mathf.AngleDifference(previousRotation, ship.Rotation) / (float)delta;
		previousRotation = ship.Rotation;

		BaseSpaceShip target = PlayerService.Instance.ships.Values
			.Where(s => s != ship && GodotObject.IsInstanceValid(s))
			.OrderBy(s => s.GlobalPosition.DistanceSquaredTo(ship.GlobalPosition))
			.FirstOrDefault();
		if (target == null)
		{
			Server.Instance.RPCId(1, Server.Instance.SetPlayerShipYaw, (int)YawEnum.IDLE);
			return;
		}

		// Forward is -Y, so the ship's heading is its rotation minus a quarter turn.
		float heading = ship.Rotation - Mathf.Pi / 2;
		float error = Mathf.AngleDifference(heading, (target.GlobalPosition - ship.GlobalPosition).Angle());
		float correction = error - angularVelocity * ANGULAR_DAMPING;
		YawEnum yaw = YawEnum.IDLE;
		if (Mathf.Abs(correction) > AIM_TOLERANCE)
		{
			yaw = correction > 0 ? YawEnum.RIGHT : YawEnum.LEFT;
		}
		Server.Instance.RPCId(1, Server.Instance.SetPlayerShipYaw, (int)yaw);
		if (Mathf.Abs(error) < AIM_TOLERANCE && sinceLastShot >= FIRE_INTERVAL)
		{
			sinceLastShot = 0;
			CombatService.Instance.RequestFire();
		}
	}
}
