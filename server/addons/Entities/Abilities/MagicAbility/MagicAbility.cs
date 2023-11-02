using Godot;
using System;

[GlobalClass]
public partial class MagicAbility : BaseAbility
{
	public override void _ProcessControl(double delta)
	{
		GD.Print("ITS MAGIC");
	}
}
