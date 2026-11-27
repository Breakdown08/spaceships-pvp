using Godot;
using System;
using System.Reflection;

namespace SpaceShipsPvP.Network;

public static class Extensions
{
	public static object RPC(this Server server, Delegate method, params Variant[] args)
	{
		server.Rpc(method.Method.Name, args);
		return new { result = true };
	}
}
