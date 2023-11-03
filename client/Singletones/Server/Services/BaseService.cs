using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SpaceShipsServer.Server
{
	public abstract class BaseService<T> where T: BaseService<T>
	{
		public static T Instance { get; private set; }
		public double Delta { get {  return Server.Instance.Delta; } }
		public virtual void _Init() { }
		public BaseService() 
		{
			Instance = (T)this;
			_Init();
		}
	}
}

