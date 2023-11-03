using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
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

