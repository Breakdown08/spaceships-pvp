using Godot;
using System;
using System.Collections.Generic;

public partial class BaseSceneStorage : Node
{
	public Dictionary<string, PackedScene> Storage {get; private set;}

	public override void _Ready()
	{
		Storage = new Dictionary<string, PackedScene>();
		_CollectScenes();
		//PackedScene test = ResourceLoader.Load("") as PackedScene;
		//test.Instantiate() as ;
	}

	public void Add(string name, string pathToScene)
	{
		Storage.Add(name, ResourceLoader.Load(pathToScene) as PackedScene);
	}

	public virtual void _CollectScenes() {}

	public PackedScene Get(string name)
	{
		return Storage[name];
	}
}
