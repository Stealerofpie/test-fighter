using Godot;
using System;

public partial class EndGameScreen : Control
{
	[Export] private Label _winnerLabel;
	[Export] private Button _newGameBtn;
	[Export] private Button _menuBtn;
	[Export] private string _newGameLink;
	[Export] private string _mainMenuLink;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_newGameBtn.GrabFocus();
		_winnerLabel.Text = DataManager.Instance.P1WinCount > DataManager.Instance.P2WinCount ? "Player one wins!" : "Player two wins!";
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnPressNewGameBtn()
	{
		GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _newGameLink);
		DataManager.Instance.ResetGame();
	}

	public void OnPressMainMenuBtn()
	{
		GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _mainMenuLink);
		DataManager.Instance.ResetGame();
	}
}
