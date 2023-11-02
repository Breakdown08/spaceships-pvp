using Godot;
using System;

public class ShipStorage : BaseSceneStorage
{
	public override void _Init()
	{
		generalPath = "res://addons/Entities/SpaceShips/";

		Register<Ship1>();
	}
}
