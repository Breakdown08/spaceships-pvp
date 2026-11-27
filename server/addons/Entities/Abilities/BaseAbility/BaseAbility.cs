using Godot;
using System;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Abilities;

[GlobalClass]
public partial class BaseAbility : Node
{
	[Export]
	public BaseSpaceShip Body {get; protected set;}
	[Export]
	public AbilityTypeEnum abilityType = AbilityTypeEnum.Control;
	[Export]
	public bool IsActive { get; protected set; } = false;
	public delegate void Performed();
	public Performed performed;

	public virtual void _ProcessControl(double delta) { }

	public virtual void _ProcessMovement(double delta) { }

	public virtual void _Perform() { }

	public void Execute()
	{
		if (IsActive && Body != null)
		{
			_Perform();
			performed?.Invoke();
		}
	}

	public override void _Process(double delta)
	{
		if (IsActive && Body != null)
		{
			switch (abilityType)
			{
				case AbilityTypeEnum.Control:
				{
					_ProcessControl(delta);
					break;
				}
				case AbilityTypeEnum.Movement:
				{
					_ProcessMovement(delta);
					break;
				}
			}
		}
	}
}
