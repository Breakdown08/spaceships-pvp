using Godot;
using System;
using System.Collections.Generic;

namespace SpaceShipsPvP.Storage;

public abstract class BaseSceneStorage
{
	private Dictionary<string, PackedScene> _storage = new Dictionary<string, PackedScene>();
	public string generalPath = "";
	public virtual void _Init() { }

	public BaseSceneStorage()
	{
		_Init();
	}

	public void Register<T>()
	{
		Add<T>(generalPath + typeof(T).Name + "/" + typeof(T).Name + ".tscn");
	}

	private void Add<T>(string pathToScene)
	{
		_storage.Add(typeof(T).FullName, ResourceLoader.Load(pathToScene) as PackedScene);
	}

	public PackedScene Get<T>()
	{
		return _storage[typeof(T).FullName];
	}

	public Node Spawn<T>()
	{
		return Get<T>().Instantiate();
	}
}
