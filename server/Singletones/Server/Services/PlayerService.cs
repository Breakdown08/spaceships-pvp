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
		public Dictionary<long, Player> listOfPlayers = new Dictionary<long, Player>();
		
		public void CreatePlayer(long idPeer)
		{
			Player player = (Player)Server.Instance.GetTree().Root.GetNode("/root/Map/Player");
			player.idPeer = idPeer;
			listOfPlayers.Add(idPeer, player);
		}

		public void RemovePlayer(long idPeer)
		{
			listOfPlayers.Remove(idPeer);
		}

		public override void _Init()
		{
			Server.Instance._multiplayer.PeerConnected += CreatePlayer;
			Server.Instance._multiplayer.PeerDisconnected += RemovePlayer;
			GD.Print(StorageService.Instance.Ships.Get<Ship1>());
		}
	}
}

