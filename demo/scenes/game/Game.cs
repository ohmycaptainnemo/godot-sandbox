using Godot;
using System;

public partial class Game : Node
{
	[Export] private PackedScene _DiceScene;
	[Export] private Timer _SpawnTimer;
	[Export] private Label _ScoreLabel;
	[Export] private Label _GameOverLabel;
	[Export] private AudioStreamPlayer _GameOverSound;
	[Export] private Fox _fox;

	private int _score;

	private void SpawnDice()
	{
		Dice dice = _DiceScene.Instantiate<Dice>();
		AddChild(dice);
		dice.OffScreen += GameOver;
	}

	private void GameOver()
	{
		GetTree().Paused = true;
		_GameOverLabel.Show();
		_GameOverSound.Play();
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_score = 0;

		_GameOverLabel.Hide();

		GetTree().Paused = false;
		_SpawnTimer.Timeout += SpawnDice;
		_fox.EatenDice += OnEatendDice;
		SpawnDice();
	}

	private void OnEatendDice()
	{
		_score++; // No need to check for overflow, no way anyone will play this game for that long XD
		_ScoreLabel.Text = _score.ToString("D4");


	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
