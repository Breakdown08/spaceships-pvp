using Godot;
using System;
using System.Collections.Generic;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		public static Server Instance { get; private set; }
		public double Delta { get; private set; }
		public const int PORT = 5005;
		WebSocketMultiplayerPeer peer;
		public SceneMultiplayer _multiplayer = new SceneMultiplayer();
		public List<object> services = new List<object> { };

		private void CollectServices()
		{
			AddChild(new EventBus());
			services.Add(new StorageService());
			services.Add(new PeerService());
			services.Add(new PlayerService());
		}

		private void Create()
		{
			WebSocketMultiplayerPeer peer = new WebSocketMultiplayerPeer();
			peer.CreateServer(PORT);
			_multiplayer.MultiplayerPeer = peer;
			_multiplayer.Poll();
			GetTree().SetMultiplayer(_multiplayer);
			GD.Print("Server listening on ", PORT);
		}

		public override void _Ready()
		{
			Instance = this;
			Create();
			//CollectServices();
			//InitStorage();
		}

		public override void _PhysicsProcess(double delta)
		{
			Delta = delta;
		}

		public override void _Process(double delta)
		{
			if (Input.IsActionJustPressed("ui_accept"))
			{
				
			}
		}
	}
}
