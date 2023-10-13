using Godot;
using System;

[GlobalClass]
public partial class WeaponAbility : BaseAbility
{
	public override void _Process(double delta)
	{

	}
}

#if TOOLS
public partial class BaseAbilityNode : EditorPlugin
{
	public void RegisterWeaponAbility()
	{
		AddAbilityNode(nameof(WeaponAbility));
	}
}
#endif
