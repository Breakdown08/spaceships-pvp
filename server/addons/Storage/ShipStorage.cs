using Godot;
using System;

public class ShipStorage : BaseSceneStorage
{
	public override void _Init()
	{
		generalPath = "res://addons/SpaceShips/";

		Register<Ship1>();
	}
}
