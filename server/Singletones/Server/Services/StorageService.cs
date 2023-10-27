using Godot;
using SpaceShipsServer.Ship;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
	public class StorageService : BaseService<StorageService>
	{
        public ShipStorage Ships { get; private set; } = new ShipStorage();
    }
}

