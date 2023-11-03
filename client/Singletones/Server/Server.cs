using Godot;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		public static Server Instance { get; private set; }
		public double Delta { get; private set; }
		public const int PORT = 5005;
		public const string ADDRESS = "127.0.0.1";
		WebSocketMultiplayerPeer client = new WebSocketMultiplayerPeer();
		public List<object> services = new List<object> { };

		private void CollectServices()
		{
			AddChild(new EventBus());
			services.Add(new PlayerService());
			services.Add(new StorageService());
		}

		private void InitConnection()
		{
			GD.Print("Connecting...");
			string url = "ws://" + ADDRESS + ":" + PORT.ToString();
			client = new WebSocketMultiplayerPeer();
			client.CreateClient(url);
			Multiplayer.MultiplayerPeer = client;
		}

		public override void _Ready()
		{
			SetProcess(false);
			Multiplayer.ConnectedToServer += OnConnectedToServer;
			Multiplayer.ServerDisconnected += OnServerDisconnected;
			Multiplayer.ConnectionFailed += OnFailedToConnect;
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
			Multiplayer.Poll();
		}

		public void OnConnectedToServer()
		{
			SetProcess(true);
			GD.Print("YES");
		}

		public void OnServerDisconnected()
		{
			SetProcess(false);
			GD.Print("disc");
		}

		public void OnFailedToConnect()
		{
			SetProcess(false);
			GD.Print("fail");
		}
	}
}
