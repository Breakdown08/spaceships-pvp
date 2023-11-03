using Godot;
using System;


#if TOOLS
public partial class BaseAbilityNode : EditorPlugin
{
	public void RegisterAbilities()
	{
		AddAbilityNode(nameof(BaseAbility));
		AddAbilityNode(nameof(MovableAbility));
		AddAbilityNode(nameof(WeaponAbility));
		AddAbilityNode(nameof(ShieldAbility));
		AddAbilityNode(nameof(MagicAbility));
	}
}
#endif
