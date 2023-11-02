using Godot;
using Godot.Collections;
using SpaceShipsClient.Ship;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsClient.Server
{
	public class StorageService : BaseService<StorageService>
	{
		public ShipStorage Ships { get; private set; } = new ShipStorage();
	}

	public partial class Server : Node
	{
		public Node GetMap()
		{
			return Instance.GetTree().Root.GetNode("/root/Map");
		}
	}
}

