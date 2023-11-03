using Godot;
using SpaceShipsServer.singletones.server;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void SetPlayerShipYaw(int state) { }

		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void SetPlayerShipEngineThrust(int state) { }

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees) 
		{
			PlayerService.Instance.listOfPlayers[idPeer].UpdateTransform(position, rotationDegrees);
		}

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		public void SpawnPlayer(long idPeer, Vector2 spawnPosition) 
		{
			GD.Print("SPAWN");
			BaseSpaceShip player = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<Ship1>();
			var map = Instance.GetMap();
			player.idPeer = idPeer;
			map.AddChild(player);
			player.GlobalPosition = spawnPosition;
			PlayerService.Instance.listOfPlayers.Add(idPeer, player);
		}

		//[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		//public static void RemovePlayer(long idPeer) 
		//{
		//	PlayerService.Instance.listOfPlayers[idPeer].Free();
		//	PlayerService.Instance.listOfPlayers.Remove(idPeer);
		//}
	}

	public class PlayerService : BaseService<PlayerService>
	{
		public Dictionary<long, BaseSpaceShip> listOfPlayers = new Dictionary<long, BaseSpaceShip>();

		public override void _Init()
		{
			//Server.Instance.Multiplayer.PeerConnected += OnPeerConnected;
			//Server.Instance.Multiplayer.PeerDisconnected += OnPeerDisconnected;
		}
	}
}

