using Godot;
using System;
using SpaceShipsServer.Ship;
using SpaceShipsServer.Server;

public partial class Player : RigidBody2D
{
	[Export]
	double engineSpeed = 200;
	[Export]
	double rotationSpeed = 700;

	public long idPeer;
	private EngineThrustEnum _engineThrust = EngineThrustEnum.IDLE;
	public EngineThrustEnum EngineThrust { get { return _engineThrust; } set { _engineThrust = value; EmitSignal(SignalName.EngineThrustChanged); } }
	private YawEnum _yaw = YawEnum.IDLE;
	public YawEnum Yaw { get { return _yaw; } set { _yaw = value; EmitSignal(SignalName.YawChanged); } }

	[Signal]
	public delegate void EngineThrustChangedEventHandler();
	[Signal]
	public delegate void YawChangedEventHandler();

	public override void _Ready()
	{
		EngineThrustChanged += OnEngineThrustChanged;
		YawChanged += OnYawChanged;
	}

	private void OnYawChanged()
	{
		ApplyTorqueImpulse((float)rotationSpeed * (int)Yaw); //заменить на что то другое
	}
	
	private void OnEngineThrustChanged()
	{
		ApplyForce(Transform.Y * (int)EngineThrust * (float)engineSpeed * (float)PlayerService.Instance.Delta); //угомонить балят
	}

	public override void _Process(double delta)
	{

	}

	public override void _PhysicsProcess(double delta)
	{
		if (idPeer != 0)
		{
			Server.Instance.Rpc(nameof(Server.Instance.UpdatePlayerTransform),
				idPeer, Position, RotationDegrees);
			GD.Print(LinearVelocity);
		}
	}


    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
		//if (Math.Abs(state.LinearVelocity.Length()) >= 10.0)
		//{
		//	//GD.Print(state.LinearVelocity.ToString());
		//	//this.newSpeed = state.LinearVelocity.Normalized();
		//	//this.newSpeed = this.maxSpeed;
		//	//state.LinearVelocity = Vector2.Zero;
		//}
    }
}


//func _integrate_forces(state):
//if abs(state.linear_velocity.length()) >= 10.0:
//print(str(state.get_linear_velocity()))
//self.new_speed = state.get_linear_velocity().normalized()
//self.new_speed = self.max_speed
//state.set_linear_velocity(Vector2())

//var dt = state.get_step()
//var gravity = state.get_total_gravity() # The default gravity, you can use your own.
//var velocity = state.get_linear_velocity()
//state.set_linear_velocity((velocity + gravity - 1) * dt)



//if self.moveSide:
//self.new_speed = get_linear_velocity().normalized()
//self.new_speed = self.new_speed / 2
//set_linear_velocity(self.new_speed)
//self.moveSide = false
//print(str(get_linear_velocity()))
//if state.linear_velocity.length() > 50.0:
//state.linear_velocity = state.linear_velocity.normalized() * 50.0