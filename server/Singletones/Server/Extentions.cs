using Godot;
using System;

namespace SpaceShipsServer.singletones.server
{
	public static class Extentions
	{
        public static object RPC(this Server.Server server, Delegate method, params Variant[] args)
        {
            server.Rpc(method.Method.Name, args);
            return 1;
        }
	}
}
