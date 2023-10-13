using Godot;
using System;

[GlobalClass]
public partial class BaseAbility : Node
{
	[Export]
	public RigidBody2D body;
	private const int NESTING_LEVEL = 3;
	public bool IsActive { get; protected set; } = false;
	public bool IsRegistered { get; private set; } = false;

	public delegate void Performed();
	public Performed performed;

	public virtual void _ProcessControl() { }

	public virtual void _Perform() { }

	public override void _EnterTree()
	{
		if (body != null) 
		{
			//body.RegisterAbility(this);
		}
	}

	public void Execute()
	{
		if (IsActive && IsRegistered)
		{
			_Perform();
			performed?.Invoke();
		}
	}

	public override void _Process(double delta)
	{
		GD.Print("BASE");
	}
}
