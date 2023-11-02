using Godot;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace SpaceShipsClient.Server
{
	public partial class Server : Node
	{
		public static Server Instance { get; private set; }
		public double Delta { get; private set; }
		public const int PORT = 5005;
		public const string ADDRESS = "127.0.0.1";
		WebSocketMultiplayerPeer peer;
		public SceneMultiplayer _multiplayer = new SceneMultiplayer();
		public List<object> services = new List<object> { };

		private void CollectServices()
		{
			AddChild(new EventBus());
			services.Add(new StorageService());
		}

		private void InitConnection()
		{
			GD.Print("Connecting...");
			string url = "ws://" + ADDRESS + ":" + PORT.ToString();
			WebSocketMultiplayerPeer peer = new WebSocketMultiplayerPeer();
			if (peer.CreateClient(url) != Error.Ok)
			{
				GD.Print("Connection error...");
				return;
			}
			_multiplayer.MultiplayerPeer = peer;
			GetTree().SetMultiplayer(_multiplayer);
		}

		public override void _Ready()
		{
			Instance = this;
			InitConnection();
			CollectServices();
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
