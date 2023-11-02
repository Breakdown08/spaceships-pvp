using Godot;
using Godot.NativeInterop;
using SpaceShipsServer.Server;
using SpaceShipsServer.Ship;
using System.Reflection;

namespace SpaceShipsServer.Server
{
	public partial class Server : Node
	{
		//[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
		//public static void UpdatePlayerTransform() { }

		// [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		// public static void SpawnPlayer() { }
		// [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
		// public static void RemovePlayer() { }
	}
}
