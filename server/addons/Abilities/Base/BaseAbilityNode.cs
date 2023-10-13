#if TOOLS
using Godot;
using System;

[Tool]
public partial class BaseAbilityNode : EditorPlugin
{
	public override void _EnterTree()
	{
		RegisterBase();
		RegisterMovable();
	}

	public override void _ExitTree()
	{
		RemoveCustomType(nameof(BaseAbility));
		RemoveCustomType(nameof(MovableAbility));
	}

	public void RegisterBase()
	{
		var texture = GD.Load<Texture2D>("res://addons/Abilities/Base/ability.png");
		var script = GD.Load<Script>($"res://addons/Abilities/Base/BaseAbility.cs");
		AddCustomType(nameof(BaseAbility), nameof(Node), script, texture);
		GD.Print("111");
	}
	public void RegisterMovable()
	{
		var texture = GD.Load<Texture2D>("res://addons/Abilities/Base/ability.png");
		var script = GD.Load<Script>($"res://addons/Abilities/Base/MovableAbility.cs");
		AddCustomType(nameof(MovableAbility), nameof(Node), script, texture);
		GD.Print("222");
	}
}
#endif
