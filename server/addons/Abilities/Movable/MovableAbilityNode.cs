#if TOOLS
using Godot;
using System;

[Tool]
public partial class MovableAbilityNode : EditorPlugin
{
	public override void _EnterTree()
	{
		var texture = GD.Load<Texture2D>("res://addons/Abilities/Base/ability.png");
		var script = GD.Load<Script>($"res://addons/Abilities/Movable/{nameof(MovableAbility)}.cs");
		AddCustomType(nameof(MovableAbility), nameof(BaseAbility), script, texture);
	}

	public override void _ExitTree()
	{
		RemoveCustomType(nameof(MovableAbility));
	}
}
#endif
