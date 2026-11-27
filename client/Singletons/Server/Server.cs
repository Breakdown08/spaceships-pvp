using Godot;
using System.Collections.Generic;
using System.Linq;
using SpaceShipsPvP.Core;

namespace SpaceShipsPvP.Network;

/// <summary>
/// Client side of the connection, autoloaded as /root/Server.
/// Declares the same RPC names as the server; the server is the authority for all game state.
/// Command line (after "--"): --address=HOST to connect elsewhere, --bot to let the ship fly itself.
/// </summary>
public partial class Server : Node
{
	public static Server Instance { get; private set; }
	public double Delta { get; private set; }
	public const int PORT = 5005;
	public const string DEFAULT_ADDRESS = "127.0.0.1";
	public bool IsBot { get; private set; }
	private WebSocketMultiplayerPeer client;
	public List<object> services = new List<object>();

	private void CollectServices()
	{
		AddChild(new EventBus());
		services.Add(new StorageService());
		services.Add(new PlayerService());
		services.Add(new CombatService());
	}

	private void InitConnection()
	{
		string[] args = OS.GetCmdlineUserArgs();
		IsBot = args.Contains("--bot");
		string address = args.FirstOrDefault(a => a.StartsWith("--address="))?.Split('=', 2)[1] ?? DEFAULT_ADDRESS;
		string url = $"ws://{address}:{PORT}";
		GD.Print("Connecting to ", url);
		client = new WebSocketMultiplayerPeer();
		client.CreateClient(url);
		Multiplayer.MultiplayerPeer = client;
	}

	public override void _Ready()
	{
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

	public void OnConnectedToServer()
	{
		GD.Print($"Connected as peer {Multiplayer.GetUniqueId()}{(IsBot ? " (bot)" : "")}");
	}

	public void OnServerDisconnected()
	{
		GD.Print("Disconnected from server");
	}

	public void OnFailedToConnect()
	{
		GD.PushError("Cannot connect to server");
	}
}
