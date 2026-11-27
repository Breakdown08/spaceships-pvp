using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SpaceShipsPvP.Abilities;

#if TOOLS

[Tool]
public partial class BaseAbilityNode : EditorPlugin
{
	public const string ICON_TEXTURE_PATH = "res://addons/Entities/Abilities/BaseAbility/ability.png";
	private List<string> _registeredAbilities = new List<string>();

	public void AddAbilityNode(string className, string iconTexturePath = ICON_TEXTURE_PATH)
	{
		var texture = GD.Load<Texture2D>(iconTexturePath);
		var script = GD.Load<Script>($"res://addons/Entities/Abilities/{className}/{className}.cs");
		AddCustomType(className, nameof(Node), script, texture);
	}

	public override void _EnterTree()
	{
		RegisterAbilities();
	}

	public override void _ExitTree()
	{
		foreach (var ability in _registeredAbilities)
		{
			if (ability == nameof(BaseAbility))
			{
				continue;
			}
			RemoveCustomType(ability);
		}
		RemoveCustomType(nameof(BaseAbility));
	}
}
#endif
