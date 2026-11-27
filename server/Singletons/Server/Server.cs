using Godot;
using System.Collections.Generic;
using SpaceShipsPvP.Core;

namespace SpaceShipsPvP.Network;

/// <summary>
/// Authoritative game server, autoloaded as /root/Server.
/// It owns the physics simulation; clients only send input and render state.
/// RPC methods are split into partial parts placed next to the service they serve,
/// and the client declares the same set of RPC names on its own Server node.
/// </summary>
public partial class Server : Node
{
	public static Server Instance { get; private set; }
	public double Delta { get; private set; }
	public const int PORT = 5005;
	private WebSocketMultiplayerPeer host;
	public List<object> services = new List<object>();

	private void CollectServices()
	{
		AddChild(new EventBus());
		services.Add(new StorageService());
		services.Add(new PeerService());
		services.Add(new PlayerService());
		services.Add(new CombatService());
	}

	private void Create()
	{
		host = new WebSocketMultiplayerPeer();
		Error error = host.CreateServer(PORT);
		if (error != Error.Ok)
		{
			GD.PushError($"Cannot listen on port {PORT}: {error}");
			GetTree().Quit(1);
			return;
		}
		Multiplayer.MultiplayerPeer = host;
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
}
