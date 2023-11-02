using Godot;
using SpaceShipsServer.Ship;
using SpaceShipsServer.singletones.server;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public static void SetPlayerShipYaw(int state)
		{
			YawEnum yaw = (YawEnum)state;
			PlayerService.Instance.listOfPlayers[Instance.Multiplayer.GetRemoteSenderId()].Yaw = yaw;
		}

		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public static void SetPlayerShipEngineThrust(int state)
		{
			EngineThrustEnum engineThrust = (EngineThrustEnum)state;
			PlayerService.Instance.listOfPlayers[Instance.Multiplayer.GetRemoteSenderId()].EngineThrust = engineThrust;
		}

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
        public static void SpawnPlayer<T>(long idPeer) 
		{
			var player = PlayerService.Instance.SpawnPlayerInRandomLocation<T>(idPeer);
			//PlayerService.Instance.listOfPlayers[idPeer] = player;
		}

        [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
        public static void RemovePlayer(long idPeer) 
		{
            PlayerService.Instance.listOfPlayers[idPeer].Free();
			PlayerService.Instance.listOfPlayers.Remove(idPeer);
		}

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
        public static void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees) { }
	}

	public class PlayerService : BaseService<PlayerService>
	{
		public Dictionary<long, BaseSpaceShip> listOfPlayers = new Dictionary<long, BaseSpaceShip>();
		
		public BaseSpaceShip SpawnPlayerInRandomLocation<T>(long idPeer)
		{
            if (Server.Instance.freePositionIndexes.Count > 0)
            {
                int freePositionIndex = Convert.ToInt32(GD.Randi() % Server.Instance.freePositionIndexes.Count);
                var spawnPosition = Server.Instance.GetSpawnPositions(Server.Instance.freePositionIndexes[freePositionIndex]);
                return Instance.SpawnPlayer<T>(idPeer, spawnPosition.GlobalPosition);
            }
			return null;
        }

		public BaseSpaceShip SpawnPlayer<T>(long idPeer, Vector2 spawnPosition)
		{
			BaseSpaceShip player = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<T>();
			var map = Server.Instance.GetMap();
			player.idPeer = idPeer;
			map.AddChild(player);
			player.GlobalPosition = spawnPosition;
			listOfPlayers[idPeer] = player;
			return player;
		}

		public void OnPeerConnected(long idPeer)
		{
			listOfPlayers.Add(idPeer, null);
			Server.Instance.RPC(Server.SpawnPlayer<Ship1>, idPeer);
		}

		public void OnPeerDisconnected(long idPeer)
		{
            Server.Instance.RPC(Server.RemovePlayer, idPeer);
        }

		public override void _Init()
		{
			//Server.Instance._multiplayer.PeerConnected += OnPeerConnected;
			//Server.Instance._multiplayer.PeerDisconnected += OnPeerDisconnected;
		}
	}
}

