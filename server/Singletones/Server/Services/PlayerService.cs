using Godot;
using SpaceShipsServer.Ship;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void SetPlayerShipYaw(int state)
		{
			YawEnum yaw = (YawEnum)state;
			PlayerService.Instance.listOfPlayers[Multiplayer.GetRemoteSenderId()].Yaw = yaw;
		}

		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void SetPlayerShipEngineThrust(int state)
		{
			EngineThrustEnum engineThrust = (EngineThrustEnum)state;
			PlayerService.Instance.listOfPlayers[Multiplayer.GetRemoteSenderId()].EngineThrust = engineThrust;
		}
	}

	public class PlayerService : BaseService<PlayerService>
	{
		public Dictionary<long, BaseSpaceShip> listOfPlayers = new Dictionary<long, BaseSpaceShip>();
		
		public void SpawnPlayerInRandomLocation(long idPeer)
		{
            if (Server.Instance.freePositionIndexes.Count > 0)
            {
                int freePositionIndex = Convert.ToInt32(GD.Randi() % Server.Instance.freePositionIndexes.Count);
                var spawnPosition = Server.Instance.GetSpawnPositions(Server.Instance.freePositionIndexes[freePositionIndex]);
                Instance.SpawnPlayer<Ship1>(idPeer, spawnPosition.GlobalPosition);
                //Server.Instance.freePositionIndexes.Remove(Server.Instance.freePositionIndexes[freePositionIndex]);
                Server.Instance.Rpc(nameof(Server.Instance.SpawnPlayer), idPeer, typeof(Ship1).FullName);
            }
        }

		public void SpawnPlayer<T>(long idPeer, Vector2 spawnPosition)
		{
			var player = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<T>();
			var map = Server.Instance.GetMap();
			player.idPeer = idPeer;
			map.AddChild(player);
			player.GlobalPosition = spawnPosition;
			listOfPlayers[idPeer] = player;
		}

		public void AddPlayer(long idPeer)
		{
			listOfPlayers.Add(idPeer, null);
			SpawnPlayerInRandomLocation(idPeer);
		}

		public void RemovePlayer(long idPeer)
		{
			listOfPlayers.Remove(idPeer);
            Server.Instance.Rpc(nameof(Server.Instance.RemovePlayer), idPeer, typeof(Ship1).FullName);
        }

		public override void _Init()
		{
			Server.Instance._multiplayer.PeerConnected += AddPlayer;
			Server.Instance._multiplayer.PeerDisconnected += RemovePlayer;
		}
	}
}

