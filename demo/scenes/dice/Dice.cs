using Godot;
using System;

public partial class Dice : Area2D
{
	private const float SPEED = 100.0f;
	private const float ROTATION_SPEED = Mathf.Tau; // Tau is 2*pi

	// Top, left and right margins based on the dice rough size. Do not want dice overlap with screen edges.
	private const float BUFFER = 80f;

	private float _RotationSpeed = ROTATION_SPEED;

	[Signal] public delegate void OffScreenEventHandler();

	[Export] private Sprite2D _sprite;

	private void CheckOffScreen()
	{
		if (Position.Y > GetViewportRect().End.Y)
		{
			EmitSignal(SignalName.OffScreen);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Rect2 ViewPortRect = GetViewportRect();

		Position = new Vector2(
			(float)GD.RandRange(ViewPortRect.Position.X + BUFFER, ViewPortRect.End.X - BUFFER),
			ViewPortRect.Position.Y - BUFFER
		);

		if (GD.Randf() < 0.5f)
		{
			_RotationSpeed *= -1;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Translate(Vector2.Down * SPEED * (float)delta);
		_sprite.Rotate(_RotationSpeed * (float)delta);
		CheckOffScreen();
	}

}
