using Godot;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Abilities;

/// <summary>
/// Turns and pushes the ship from its held input state once per physics tick,
/// so the speed does not depend on how often a client sends input.
/// </summary>
[GlobalClass]
public partial class MovableAbility : BaseAbility
{
	[Export]
	double engineSpeed = 5000;
	[Export]
	double rotationSpeed = 50;

	public override void _PhysicsProcess(double delta)
	{
		if (!IsActive || Body == null)
		{
			return;
		}
		if (Body.Yaw != YawEnum.IDLE)
		{
			Body.ApplyTorqueImpulse((float)rotationSpeed * (int)Body.Yaw);
		}
		if (Body.EngineThrust != EngineThrustEnum.IDLE)
		{
			Body.ApplyForce(Body.Transform.Y * (int)Body.EngineThrust * (float)engineSpeed * (float)delta);
		}
	}
}
