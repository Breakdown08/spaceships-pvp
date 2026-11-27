using Godot;
using Godot.Collections;
using System.Collections.Generic;
using SpaceShipsPvP.Storage;

namespace SpaceShipsPvP.Network;

public class StorageService : BaseService<StorageService>
{
	public ShipStorage Ships { get; private set; } = new ShipStorage();
	public ProjectileStorage Projectiles { get; private set; } = new ProjectileStorage();
}

public partial class Server : Node
{
	private readonly List<int> freeSpawnIndexes = new List<int>();

	private void InitStorage()
	{
		freeSpawnIndexes.Clear();
		for (int i = 0; i < GetSpawnPositions().Count; i++)
		{
			freeSpawnIndexes.Add(i);
		}
	}

	public Node GetMap()
	{
		return GetTree().Root.GetNode("/root/Map");
	}

	public Array<Node> GetSpawnPositions()
	{
		return GetTree().Root.GetNode("/root/Map/SpawnPoints").GetChildren();
	}

	public Vector2 GetSpawnPosition(int index)
	{
		return ((Marker2D)GetSpawnPositions()[index]).GlobalPosition;
	}

	/// <summary>
	/// Takes a random free spawn point, so two ships never spawn on top of each other.
	/// </summary>
	public bool TryReserveSpawnPosition(out int index)
	{
		index = -1;
		if (freeSpawnIndexes.Count == 0)
		{
			return false;
		}
		int slot = (int)(GD.Randi() % (uint)freeSpawnIndexes.Count);
		index = freeSpawnIndexes[slot];
		freeSpawnIndexes.RemoveAt(slot);
		return true;
	}

	public void ReleaseSpawnPosition(int index)
	{
		if (!freeSpawnIndexes.Contains(index))
		{
			freeSpawnIndexes.Add(index);
		}
	}
}
