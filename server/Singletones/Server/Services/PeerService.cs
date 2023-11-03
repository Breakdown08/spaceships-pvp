using Godot;
using System;
using System.Runtime.CompilerServices;


namespace SpaceShipsServer.Server
{
	public class PeerService : BaseService<PeerService>
	{
		private void OnPeerConnected(long id)
		{
			GD.Print("Peer connected: ", id);
		}

		private void OnPeerDisconnected(long id)
		{
			GD.Print("Peer disconnected: ", id);
		}

		private void OnPacketReceived(long id, byte[] packet)
		{

		}

		public override void _Init()
		{
			Server.Instance.Multiplayer.PeerConnected += OnPeerConnected;
			Server.Instance.Multiplayer.PeerDisconnected += OnPeerDisconnected;
			//Server.Instance.Multiplayer.PeerPacket += OnPacketReceived;
		}
	}
}
