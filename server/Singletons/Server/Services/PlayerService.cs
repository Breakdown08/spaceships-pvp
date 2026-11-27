using Godot;
using System;
using System.Collections.Generic;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Network;

public partial class Server : Node
{
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void SetPlayerShipYaw(int state)
	{
		PlayerService.Instance.SetYaw(Multiplayer.GetRemoteSenderId(), (YawEnum)Math.Clamp(state, -1, 1));
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void SetPlayerShipEngineThrust(int state)
	{
		PlayerService.Instance.SetEngineThrust(Multiplayer.GetRemoteSenderId(), (EngineThrustEnum)Math.Clamp(state, -1, 1));
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees) { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
	public void SpawnPlayer(long idPeer, Vector2 spawnPosition)
	{
		PlayerService.Instance.SpawnPlayer<Ship1>(idPeer, spawnPosition);
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
	public void RemovePlayer(long idPeer)
	{
		PlayerService.Instance.RemovePlayer(idPeer);
	}
}

/// <summary>
/// Ships by peer id: spawn on connect, removal on disconnect, input from clients.
/// </summary>
public class PlayerService : BaseService<PlayerService>
{
	public Dictionary<long, BaseSpaceShip> ships = new Dictionary<long, BaseSpaceShip>();
	private readonly Dictionary<long, int> spawnIndexes = new Dictionary<long, int>();

	public bool TryGetShip(long idPeer, out BaseSpaceShip ship)
	{
		return ships.TryGetValue(idPeer, out ship) && GodotObject.IsInstanceValid(ship);
	}

	public Vector2 GetSpawnPosition(long idPeer)
	{
		return Server.Instance.GetSpawnPosition(spawnIndexes[idPeer]);
	}

	public BaseSpaceShip SpawnPlayer<T>(long idPeer, Vector2 spawnPosition)
	{
		BaseSpaceShip ship = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<T>();
		ship.idPeer = idPeer;
		Server.Instance.GetMap().AddChild(ship);
		ship.GlobalPosition = spawnPosition;
		ships[idPeer] = ship;
		GD.Print($"Spawned ship of peer {idPeer} at {spawnPosition}");
		return ship;
	}

	public void RemovePlayer(long idPeer)
	{
		if (ships.Remove(idPeer, out BaseSpaceShip ship))
		{
			ship.QueueFree();
			GD.Print($"Removed ship of peer {idPeer}");
		}
	}

	public void SetYaw(long idPeer, YawEnum yaw)
	{
		if (TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.Yaw = yaw;
		}
	}

	public void SetEngineThrust(long idPeer, EngineThrustEnum engineThrust)
	{
		if (TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.EngineThrust = engineThrust;
		}
	}

	private void OnPeerConnected(long idPeer)
	{
		// A late joiner first receives the ships that are already in the game.
		foreach ((long id, BaseSpaceShip ship) in ships)
		{
			Server.Instance.RPCId(idPeer, Server.Instance.SpawnPlayer, id, ship.GlobalPosition);
			Server.Instance.RPCId(idPeer, Server.Instance.UpdateShipHealth, id, ship.Health);
		}
		if (!Server.Instance.TryReserveSpawnPosition(out int index))
		{
			GD.PushWarning($"No free spawn point for peer {idPeer}, the map is full");
			return;
		}
		spawnIndexes[idPeer] = index;
		Server.Instance.RPC(Server.Instance.SpawnPlayer, idPeer, Server.Instance.GetSpawnPosition(index));
	}

	private void OnPeerDisconnected(long idPeer)
	{
		if (spawnIndexes.Remove(idPeer, out int index))
		{
			Server.Instance.ReleaseSpawnPosition(index);
		}
		if (ships.ContainsKey(idPeer))
		{
			Server.Instance.RPC(Server.Instance.RemovePlayer, idPeer);
		}
	}

	public override void _Init()
	{
		Server.Instance.Multiplayer.PeerConnected += OnPeerConnected;
		Server.Instance.Multiplayer.PeerDisconnected += OnPeerDisconnected;
	}
}
