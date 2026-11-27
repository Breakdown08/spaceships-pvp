using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SpaceShipsPvP.Storage;

namespace SpaceShipsPvP.Network;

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
