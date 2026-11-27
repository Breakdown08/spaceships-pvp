using Godot;
using SpaceShipsPvP.Storage;

namespace SpaceShipsPvP.Network;

public class StorageService : BaseService<StorageService>
{
	public ShipStorage Ships { get; private set; } = new ShipStorage();
	public ProjectileStorage Projectiles { get; private set; } = new ProjectileStorage();
}

public partial class Server : Node
{
	public Node GetMap()
	{
		return GetTree().Root.GetNode("/root/Map");
	}
}
