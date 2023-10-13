using Godot;
using System;
using System.Collections.Generic;

namespace SpaceShipsServer.Server
{
    public partial class Server : Node
	{
		public const int PORT = 5005;
		WebSocketMultiplayerPeer peer;
		public SceneMultiplayer _multiplayer = new SceneMultiplayer();
		public List<object> services = new List<object> { };

		private void CollectServices()
		{
			AddChild(new EventBus());
			services.Add(new PeerService(this));
			services.Add(new PlayerService(this));
		}

		private void Create()
		{
			WebSocketMultiplayerPeer peer = new WebSocketMultiplayerPeer();
			peer.CreateServer(PORT);
			_multiplayer.MultiplayerPeer = peer;
			GetTree().SetMultiplayer(_multiplayer);
			GD.Print("Server listening on ", PORT);
		}

		public override void _Ready()
		{
			Create();
			CollectServices();
		}
	}
}
