using SpaceShipsPvP.Entities;

namespace SpaceShipsPvP.Storage;

public class ProjectileStorage : BaseSceneStorage
{
	public override void _Init()
	{
		generalPath = "res://addons/Entities/";

		Register<Projectile>();
	}
}
