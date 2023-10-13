using Godot;
using System;

[GlobalClass]
public partial class MovableAbility : BaseAbility
{
	public int testVar = 228;

	public override void _Process(double delta)
	{

	}
}

#if TOOLS
public partial class BaseAbilityNode : EditorPlugin
{
	public void RegisterMovableAbility()
	{
		AddAbilityNode(nameof(MovableAbility));
	}
}
#endif
