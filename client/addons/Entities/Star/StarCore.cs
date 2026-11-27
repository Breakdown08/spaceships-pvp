using Godot;
using System;

namespace SpaceShipsPvP.Entities;

public partial class StarCore : Node3D
{
	Node3D shape;
	Vector3 rotationVector = new Vector3(0, 1, 0);
	
	public override void _Ready()
	{
		shape = GetNode<Node3D>("CSGSphere3D");
	}
	
	public override void _Process(double delta)
	{
		//shape.Rotate(rotationVector, 1 * (float)delta);
	}
}
