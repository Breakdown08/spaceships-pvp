using Godot;
using System;

namespace SpaceShipsPvP.Entities;

public partial class StarViewport : SubViewport
{
	private Sprite2D screen;
	
	public override void _Ready()
	{
		screen = GetParent().GetNode<Sprite2D>("Screen");	
	}

	public override void _Process(double delta)
	{
		screen.Texture = GetTexture();
	}
}
