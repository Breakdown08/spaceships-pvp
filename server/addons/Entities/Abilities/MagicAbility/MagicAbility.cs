using Godot;
using System;

namespace SpaceShipsPvP.Abilities;

[GlobalClass]
public partial class MagicAbility : BaseAbility
{
	public override void _ProcessControl(double delta)
	{
		GD.Print("ITS MAGIC");
	}
}
