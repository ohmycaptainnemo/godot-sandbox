using Godot;
using System;

public partial class Fox : Area2D
{
	private const float BUFFER = 50.0f;

	[Signal] public delegate void EatenDiceEventHandler();

	[Export] private Sprite2D _sprite;
	[Export] private AudioStreamPlayer2D _EatSound;
	[Export] private float _speed;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		float move = Input.GetAxis("fox_left", "fox_right");
		Translate(Vector2.Right * move * _speed * (float)delta);

		Rect2 ViewPortRect = GetViewportRect();

		Position = new Vector2(
			Mathf.Clamp(Position.X, ViewPortRect.Position.X + BUFFER, ViewPortRect.End.X - BUFFER),
			Position.Y
		);

		if (!Mathf.IsZeroApprox(move))
		{
			_sprite.FlipH = move > 0.0f;

		}
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Dice dice)
		{
			_EatSound.Play();
			dice.QueueFree();
			EmitSignal(SignalName.EatenDice);
		}
	}
}
