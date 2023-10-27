using Godot;
using System;

public class ShipStorage : BaseSceneStorage
{
	public override void _Init()
	{
		Add<Ship1>("res://addons/SpaceShips/Ship1/ship_1.tscn");
	}
}
