using Godot;
using System;

[GlobalClass]
public partial class MovableAbility : BaseAbility
{
	public int testVar = 228;


	public override void _Process(double delta)
	{
		GD.Print("Movable");
	}
}
