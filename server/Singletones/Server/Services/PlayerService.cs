using Godot;
using SpaceShipsServer.Ship;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
    public partial class Server : Node
    {
        [Rpc]
        public void SetPlayerShipYaw(int state)
        {
            YawEnum yaw = (YawEnum)state;
            PlayerService.Instance.listOfPlayers[Multiplayer.GetRemoteSenderId()].Yaw = yaw;
        }

        [Rpc]
        public void SetPlayerShipEngineThrust(int state)
        {
            EngineThrustEnum engineThrust = (EngineThrustEnum)state;
            PlayerService.Instance.listOfPlayers[Multiplayer.GetRemoteSenderId()].EngineThrust = engineThrust;
        }
    }

    public class PlayerService : BaseService<PlayerService>
	{
		public PlayerService(Server server) : base(server) { }

		public Dictionary<long, Player> listOfPlayers = new Dictionary<long, Player>();
        
		public void CreatePlayer(long idPeer)
		{
            Player player = (Player)Server.GetTree().Root.GetNode("/root/Map/Player");
            listOfPlayers.Add(idPeer, player);
        }

        public void RemovePlayer(long idPeer)
        {
            listOfPlayers.Remove(idPeer);
        }

        public override void _Init()
		{
			Server._multiplayer.PeerConnected += CreatePlayer;
			Server._multiplayer.PeerDisconnected += RemovePlayer;
		}
	}
}

