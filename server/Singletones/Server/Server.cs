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
		WebSocketMultiplayerPeer host;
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
			host = new WebSocketMultiplayerPeer();
			host.CreateServer(PORT);
			Multiplayer.MultiplayerPeer = host;
			Multiplayer.Poll();
			GD.Print("Server listening on ", PORT);
		}

		public override void _Ready()
		{
			Instance = this;
			Create();
			CollectServices();
			InitStorage();
		}

		public override void _PhysicsProcess(double delta)
		{
			Delta = delta;
		}

		public override void _Process(double delta)
		{
			if (Input.IsActionJustPressed("ui_accept"))
			{
				foreach (var key in PlayerService.Instance.listOfPlayers.Keys)
				{
					Instance.Rpc(nameof(Instance.UpdatePlayerTransform), key, new Vector2(2, 4));
					GD.Print("chek",key,PlayerService.Instance.listOfPlayers[key].idPeer);
					//Instance.Rpc(nameof(Instance.SpawnPlayer), key, new Vector2(2, 4));
				}
			}
		}
	}
}
