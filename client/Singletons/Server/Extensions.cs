using Godot;
using System;

namespace SpaceShipsPvP.Network;

/// <summary>
/// Type-safe RPC calls: pass the method itself instead of its name as a string.
/// </summary>
public static class Extensions
{
	public static void RPC(this Server server, Delegate method, params Variant[] args)
	{
		server.Rpc(method.Method.Name, args);
	}

	public static void RPCId(this Server server, long peerId, Delegate method, params Variant[] args)
	{
		server.RpcId(peerId, method.Method.Name, args);
	}
}
