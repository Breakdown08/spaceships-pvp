using System.Reflection;

namespace SpaceShipsServer.singletones
{
	public static class ClientRPC
	{
		public static string MySuperCustomMethod() { return MethodBase.GetCurrentMethod().Name; }
	}
}
