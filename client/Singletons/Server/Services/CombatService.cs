using Godot;
using System.Collections.Generic;
using SpaceShipsPvP.Entities;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Network;

public partial class Server : Node
{
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void Fire() { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void SpawnProjectile(long projectileId, long ownerPeer, Vector2 position, Vector2 velocity)
	{
		CombatService.Instance.SpawnProjectile(projectileId, position, velocity);
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void DespawnProjectile(long projectileId)
	{
		CombatService.Instance.DespawnProjectile(projectileId);
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void UpdateShipHealth(long idPeer, int health)
	{
		if (PlayerService.Instance.TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.SetHealth(health);
			GD.Print($"Peer {idPeer} health {health}");
		}
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void RespawnShip(long idPeer, Vector2 position)
	{
		if (PlayerService.Instance.TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.Snap(position);
			GD.Print($"Peer {idPeer} respawned");
		}
	}
}

/// <summary>
/// Renders projectiles the server announced; hits and damage are decided by the server.
/// </summary>
public class CombatService : BaseService<CombatService>
{
	private readonly Dictionary<long, Projectile> projectiles = new Dictionary<long, Projectile>();

	public void RequestFire()
	{
		Server.Instance.RPCId(1, Server.Instance.Fire);
	}

	public void SpawnProjectile(long projectileId, Vector2 position, Vector2 velocity)
	{
		Projectile projectile = (Projectile)StorageService.Instance.Projectiles.Spawn<Projectile>();
		projectile.Setup(velocity);
		Server.Instance.GetMap().AddChild(projectile);
		projectile.GlobalPosition = position;
		projectiles[projectileId] = projectile;
	}

	public void DespawnProjectile(long projectileId)
	{
		if (projectiles.Remove(projectileId, out Projectile projectile) && GodotObject.IsInstanceValid(projectile))
		{
			projectile.QueueFree();
		}
	}
}
