using Godot;
using System.Collections.Generic;
using SpaceShipsPvP.Ships;

namespace SpaceShipsPvP.Network;

public partial class Server : Node
{
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void SetPlayerShipYaw(int state) { }

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void SetPlayerShipEngineThrust(int state) { }

	[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	public void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees)
	{
		if (PlayerService.Instance.TryGetShip(idPeer, out BaseSpaceShip ship))
		{
			ship.UpdateTransform(position, rotationDegrees);
		}
	}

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
/// Ships seen by this client, by peer id; the local one takes input and the camera.
/// </summary>
public class PlayerService : BaseService<PlayerService>
{
	public Dictionary<long, BaseSpaceShip> ships = new Dictionary<long, BaseSpaceShip>();

	public bool TryGetShip(long idPeer, out BaseSpaceShip ship)
	{
		return ships.TryGetValue(idPeer, out ship) && GodotObject.IsInstanceValid(ship);
	}

	public void SpawnPlayer<T>(long idPeer, Vector2 spawnPosition)
	{
		if (TryGetShip(idPeer, out BaseSpaceShip existing))
		{
			existing.Snap(spawnPosition);
			return;
		}
		bool isLocal = idPeer == Server.Instance.Multiplayer.GetUniqueId();
		BaseSpaceShip ship = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<T>();
		ship.Init(idPeer, isLocal);
		Server.Instance.GetMap().AddChild(ship);
		ship.Snap(spawnPosition);
		ships[idPeer] = ship;
		GD.Print($"Spawned ship of peer {idPeer}{(isLocal ? " (you)" : "")}");
	}

	public void RemovePlayer(long idPeer)
	{
		if (ships.Remove(idPeer, out BaseSpaceShip ship))
		{
			ship.QueueFree();
			GD.Print($"Removed ship of peer {idPeer}");
		}
	}
}
