using Godot;
using Godot.Collections;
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

    public partial class Server : Node
    {
        private void InitStorage()
        {
            ResetFreePositionIndexes();
        }

        public Node GetMap()
        {
            return Instance.GetTree().Root.GetNode("/root/Map");
        }

        public Array<Node> GetSpawnPositions()
        { 
            return Instance.GetTree().Root.GetNode("/root/Map/SpawnPoints").GetChildren();
        }

        public Marker2D GetSpawnPositions(int index)
        {
            return (Marker2D)GetSpawnPositions()[index];
        }

        public List<int> freePositionIndexes = new List<int>();
        
        private void ResetFreePositionIndexes()
        {
            freePositionIndexes.Clear();
            for (int i = 0; i < GetSpawnPositions().Count; i++)
            {
                freePositionIndexes.Add(i);
            }
        }
    }
}

