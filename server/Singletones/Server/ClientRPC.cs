using Godot;
using Godot.NativeInterop;
using System.Reflection;

namespace SpaceShipsPvP.Network;

public partial class Server : Node
{
	//[Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
	//public static void UpdatePlayerTransform() { }

	// [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
	// public static void SpawnPlayer() { }
	// [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable, CallLocal = true)]
	// public static void RemovePlayer() { }
}
