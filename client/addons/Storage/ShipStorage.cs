using Godot;
using System;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Storage;

public class ShipStorage : BaseSceneStorage
{
	public override void _Init()
	{
		generalPath = "res://addons/Entities/SpaceShips/";

		Register<Ship1>();
	}
}
