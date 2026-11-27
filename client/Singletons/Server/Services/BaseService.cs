namespace SpaceShipsPvP.Network;

/// <summary>
/// A plain C# service with a static instance; Server creates services in CollectServices.
/// </summary>
public abstract class BaseService<T> where T : BaseService<T>
{
	public static T Instance { get; private set; }
	public double Delta { get { return Server.Instance.Delta; } }
	public virtual void _Init() { }

	public BaseService()
	{
		Instance = (T)this;
		_Init();
	}
}
