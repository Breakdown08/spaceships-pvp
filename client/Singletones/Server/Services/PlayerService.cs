using Godot;
using SpaceShipsClient.Ship;
using SpaceShipsClient.singletones.server;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsClient.Server
{
	public partial class Server : Node
	{
		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public static void SetPlayerShipYaw(int state) { }

		[Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public static void SetPlayerShipEngineThrust(int state) { }

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		public static void UpdatePlayerTransform(long idPeer, Vector2 position, float rotationDegrees) { }

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		public static void SpawnPlayer<T>(long idPeer, Vector2 spawnPosition) 
		{
			BaseSpaceShip player = (BaseSpaceShip)StorageService.Instance.Ships.Spawn<T>();
			var map = Instance.GetMap();
			player.idPeer = idPeer;
			map.AddChild(player);
			player.GlobalPosition = spawnPosition;
			PlayerService.Instance.listOfPlayers[idPeer] = player;
		}

		[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		public static void RemovePlayer(long idPeer) 
		{
			PlayerService.Instance.listOfPlayers[idPeer].Free();
			PlayerService.Instance.listOfPlayers.Remove(idPeer);
		}
	}

	public class PlayerService : BaseService<PlayerService>
	{
		public Dictionary<long, BaseSpaceShip> listOfPlayers = new Dictionary<long, BaseSpaceShip>();
	}
}

