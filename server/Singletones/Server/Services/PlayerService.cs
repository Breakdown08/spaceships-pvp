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
		public void SetPlayerShipYaw(int state)
		{
			YawEnum yaw = (YawEnum)state;
			PlayerService.Instance.listOfPlayers[Instance.Multiplayer.GetRemoteSenderId()].Yaw = yaw;
		}

		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void SetPlayerShipEngineThrust(int state)
		{
			EngineThrustEnum engineThrust = (EngineThrustEnum)state;
			PlayerService.Instance.listOfPlayers[Instance.Multiplayer.GetRemoteSenderId()].EngineThrust = engineThrust;
		}
		
		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees) 
		{
			GD.Print("SENDTR");	
		}

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		public void SpawnPlayer(long idPeer, Vector2 spawnPosition) 
		{
			PlayerService.Instance.SpawnPlayer<Ship1>(idPeer, spawnPosition);
		}

		//[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		//public void RemovePlayer(long idPeer) 
		//{
		//	PlayerService.Instance.listOfPlayers[idPeer].Free();
		//	PlayerService.Instance.listOfPlayers.Remove(idPeer);
		//}


	}

	public class PlayerService : BaseService<PlayerService>
	{
		public Dictionary<long, BaseSpaceShip> listOfPlayers = new Dictionary<long, BaseSpaceShip>();
		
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
			Vector2 spawnPosition = Server.Instance.GetRandomSpawnPosition();
			if (spawnPosition != Vector2.Zero)
			{
				Server.Instance.RPC(Server.Instance.SpawnPlayer, idPeer, spawnPosition);
			}
		}

		public void OnPeerDisconnected(long idPeer)
		{
			//Server.Instance.RPC(Server.Instance.RemovePlayer, idPeer);
		}

		public override void _Init()
		{
			Server.Instance.Multiplayer.PeerConnected += OnPeerConnected;
			Server.Instance.Multiplayer.PeerDisconnected += OnPeerDisconnected;
		}
	}
}

