using Godot;
using System;

public partial class Dice : Area2D
{
	private float _RotationSpeed = DiceRules.ROTATION_SPEED;

	[Signal] public delegate void OffScreenEventHandler();

	[Export] private Sprite2D _sprite;

	private void CheckOffScreen()
	{
		if (DiceRules.IsOffScreen(Position.Y, GetViewportRect().End.Y))
		{
			EmitSignal(SignalName.OffScreen);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Rect2 ViewPortRect = GetViewportRect();

		Position = new Vector2(
			DiceRules.SpawnX(ViewPortRect.Position.X, ViewPortRect.End.X, GD.Randf()),
			DiceRules.SpawnY(ViewPortRect.Position.Y)
		);

		_RotationSpeed = DiceRules.RotationSpeed(GD.Randf());
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Translate(Vector2.Down * DiceRules.SPEED * (float)delta);
		_sprite.Rotate(_RotationSpeed * (float)delta);
		CheckOffScreen();
	}

}
