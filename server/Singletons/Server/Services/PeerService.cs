using Godot;

namespace SpaceShipsPvP.Network;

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

	public override void _Init()
	{
		Server.Instance.Multiplayer.PeerConnected += OnPeerConnected;
		Server.Instance.Multiplayer.PeerDisconnected += OnPeerDisconnected;
	}
}
