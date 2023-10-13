#if TOOLS
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

[Tool]
public partial class BaseAbilityNode : EditorPlugin
{
	public const string ICON_TEXTURE_PATH = "res://addons/Abilities/BaseAbility/ability.png";
    private const string REGISTERED = "Register";

    public IEnumerable<string> GetChildAbilites()
	{
		List<string> list = new List<string>();
		Type type = typeof(BaseAbilityNode);
		List<MethodInfo> methods = type.GetMethods().Where(x => x.Name.Contains(REGISTERED)).ToList();
		foreach (MethodInfo method in methods)
		{
			list.Add(method.Name.Replace(REGISTERED, ""));
		}
		list.Remove("BaseAbility");
		return list;
	}

	public void AddAbilityNode(string className, string iconTexturePath = ICON_TEXTURE_PATH)
	{
		var texture = GD.Load<Texture2D>(iconTexturePath);
		var script = GD.Load<Script>($"res://addons/Abilities/{className}/{className}.cs");
		AddCustomType(className, nameof(Node), script, texture);
	}

	public void RegisterBaseAbility()
	{
		AddAbilityNode(nameof(BaseAbility));
	}

	public override void _EnterTree()
	{
		RegisterBaseAbility();
		foreach (var ability in GetChildAbilites()) 
		{
			Call(REGISTERED + ability);
		}
	}

	public override void _ExitTree()
	{
		foreach (var ability in GetChildAbilites())
		{
			RemoveCustomType(ability);
		}
		RemoveCustomType(nameof(BaseAbility));
	}
}
#endif
