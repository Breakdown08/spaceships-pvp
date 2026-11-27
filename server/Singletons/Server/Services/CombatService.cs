using Godot;
using System.Collections.Generic;
using System.Linq;
using SpaceShipsPvP.Abilities;
using SpaceShipsPvP.Entities;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Network;

public partial class Server : Node
{
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void Fire()
	{
		CombatService.Instance.OnFireRequested(Multiplayer.GetRemoteSenderId());
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void SpawnProjectile(long projectileId, long ownerPeer, Vector2 position, Vector2 velocity) { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void DespawnProjectile(long projectileId) { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void UpdateShipHealth(long idPeer, int health) { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void RespawnShip(long idPeer, Vector2 position) { }
}

/// <summary>
/// Shooting is decided on the server only: the client asks to fire,
/// the server checks the weapon cooldown, simulates the projectile and detects hits.
/// </summary>
public class CombatService : BaseService<CombatService>
{
	private long nextProjectileId = 1;
	private readonly Dictionary<long, Projectile> projectiles = new Dictionary<long, Projectile>();

	public void OnFireRequested(long idPeer)
	{
		if (PlayerService.Instance.TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.GetChildren().OfType<WeaponAbility>().FirstOrDefault()?.Execute();
		}
	}

	public void Fire(BaseSpaceShip owner, Vector2 position, Vector2 velocity, int damage, double lifetime)
	{
		long projectileId = nextProjectileId++;
		Projectile projectile = (Projectile)StorageService.Instance.Projectiles.Spawn<Projectile>();
		projectile.Setup(projectileId, owner.idPeer, velocity, damage, lifetime);
		Server.Instance.GetMap().AddChild(projectile);
		projectile.GlobalPosition = position;
		projectiles[projectileId] = projectile;
		Server.Instance.RPC(Server.Instance.SpawnProjectile, projectileId, owner.idPeer, position, velocity);
	}

	public void OnProjectileHit(Projectile projectile, Node2D body)
	{
		if (!Despawn(projectile) || body is not BaseSpaceShip target)
		{
			return;
		}
		bool destroyed = target.ApplyDamage(projectile.Damage);
		GD.Print($"Peer {projectile.OwnerPeer} hit peer {target.idPeer}, health {target.Health}");
		Server.Instance.RPC(Server.Instance.UpdateShipHealth, target.idPeer, target.Health);
		if (destroyed)
		{
			Respawn(target, projectile.OwnerPeer);
		}
	}

	public void OnProjectileExpired(Projectile projectile)
	{
		Despawn(projectile);
	}

	private bool Despawn(Projectile projectile)
	{
		if (!projectiles.Remove(projectile.Id))
		{
			return false;
		}
		projectile.QueueFree();
		Server.Instance.RPC(Server.Instance.DespawnProjectile, projectile.Id);
		return true;
	}

	private void Respawn(BaseSpaceShip ship, long killerPeer)
	{
		GD.Print($"Peer {killerPeer} destroyed peer {ship.idPeer}");
		Vector2 position = PlayerService.Instance.GetSpawnPosition(ship.idPeer);
		ship.Teleport(position);
		ship.RestoreHealth();
		Server.Instance.RPC(Server.Instance.RespawnShip, ship.idPeer, position);
		Server.Instance.RPC(Server.Instance.UpdateShipHealth, ship.idPeer, ship.Health);
	}
}
