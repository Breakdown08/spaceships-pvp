using Godot;
using System;
using System.Collections.Generic;

public abstract class BaseSceneStorage
{
	private Dictionary<string, PackedScene> _storage = new Dictionary<string, PackedScene>();

	public virtual void _Init() { }

	public BaseSceneStorage()
	{
		_Init();
	}

	public void Add<T>(string pathToScene)
	{
        _storage.Add(typeof(T).FullName, ResourceLoader.Load(pathToScene) as PackedScene);
	}

	public PackedScene Get<T>()
	{
		return _storage[typeof(T).FullName];
	}
}

