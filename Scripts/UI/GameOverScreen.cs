using Godot;
using System;

public partial class GameOverScreen : Control
{
	[Export] private Label _playerWinsLabel;
	[Export] private Button _replayButton;
	[Export] private string _startLevel;
	[Export] private string _endGameScreen;
	[Export] private Label _P1WinCountLabel;
	[Export] private Label _P2WinCountLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void UpdateWinnerText(string text)
	{
		_playerWinsLabel.Text = text;
		_replayButton.GrabFocus();
		_P1WinCountLabel.Text = $"{DataManager.Instance.P1WinCount} wins";
		_P2WinCountLabel.Text = $"{DataManager.Instance.P2WinCount} wins";

		if (DataManager.Instance.CheckForWin)
		{
			_replayButton.Text = "Game over!";
		}
	}

	public void OnPlayButtonPressed()
	{
		GetTree().Paused = false;

		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));

		if (DataManager.Instance.CheckForWin)
		{
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _endGameScreen);
		}
		else
		{
			DataManager.Instance.RandomiseLevel();
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _startLevel);
		}
	}
}
