using Godot;
using System;

public partial class Collectable : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnBodyEntered(Node body)
	{
		if(body is CharacterBody2D)
		{
			GD.Print("Collected!");
			QueueFree();
		}
	}

}