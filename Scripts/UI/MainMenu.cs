using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private PackedScene _startLevel;

	private void OnStartButtonUp()
	{
		//SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));
		if (_startLevel != null)
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToPacked, _startLevel);
	}

	private void OnStartButtonPressed()
	{
		//SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));
		if (_startLevel != null)
			GetTree().ChangeSceneToPacked(_startLevel);
	}

	private void OnSettingsButtonPressed()
	{
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/PressButton.mp3"));
		DataManager.Instance.GameSettings.RogueMode = false;
	}

	private void OnExitButtonPressed()
	{
		GetTree().Quit();
	}

	private void OnPauseMusicButton()
	{
		SoundManager.Instance.PauseMusic();
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Button startButton = GetNode<Button>("MarginContainer/VBoxContainer/StartButton");

		startButton.GrabFocus();

		//SoundManager.Instance.PlayMusic(GD.Load<AudioStream>("res://Audio/Music/Song01.mp3"));
	}

	public static void OnFocusChanged()
	{
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/UI/NavigateButton.mp3"));
	}
}
