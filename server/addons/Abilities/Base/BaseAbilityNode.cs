#if TOOLS
using Godot;
using System;

[Tool]
public partial class BaseAbilityNode : EditorPlugin
{
	public override void _EnterTree()
	{
		var texture = GD.Load<Texture2D>("res://addons/Abilities/Base/ability.png");
		var script = GD.Load<Script>($"res://addons/Abilities/Base/{nameof(BaseAbility)}.cs");
		AddCustomType(nameof(BaseAbility), nameof(Node), script, texture);
	}

	public override void _ExitTree()
	{
		RemoveCustomType(nameof(BaseAbility));
	}
}
#endif
