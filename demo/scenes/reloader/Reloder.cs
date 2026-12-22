using Godot;
using System;

public partial class Reloder : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("reload"))
		{
			GetTree().ReloadCurrentScene();
		}
	}
}