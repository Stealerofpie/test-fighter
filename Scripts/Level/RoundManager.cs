using Godot;
using System;

public partial class RoundManager : Node
{
	[Export] public Player PlayerOne;
	[Export] public Player PlayerTwo;
	[Export] private GameOverScreen _gameOverScreen;
	[Export] private Camera2d _camera;
	
	private Node2D _levelDetails;
	private Player _winner;
	private Player _loser;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public void Initialise(Node2D levelDetails)
	{
		_levelDetails = levelDetails;

		PlayerOne.MaxHitsReached += OnMaxHitsReached;
		PlayerTwo.MaxHitsReached += OnMaxHitsReached;

		PlayerOne.GlobalPosition = _levelDetails.GetNode<Marker2D>("PlayerOneMarker").GlobalPosition;
		PlayerTwo.GlobalPosition = _levelDetails.GetNode<Marker2D>("PlayerTwoMarker").GlobalPosition;
		PlayerOne.StartPos = _levelDetails.GetNode<Marker2D>("PlayerOneMarker").GlobalPosition;
		PlayerTwo.StartPos = _levelDetails.GetNode<Marker2D>("PlayerTwoMarker").GlobalPosition;
	}

	public override void _ExitTree()
	{
		PlayerOne.MaxHitsReached -= OnMaxHitsReached;
		PlayerTwo.MaxHitsReached -= OnMaxHitsReached;

		base._ExitTree();
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnMaxHitsReached(int playerID)
	{
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Other/DeathEcho.mp3"));
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/DeathScream.mp3"), randomisePitch: true);
		
		Engine.TimeScale = 0.5;

		_winner = PlayerOne.PlayerID != playerID ? PlayerOne : PlayerTwo;
		_loser = PlayerOne.PlayerID == playerID ? PlayerOne : PlayerTwo;

		_loser.SetDead();

		_camera?.AddTrauma(25);
		
		GetNode<Timer>("SlowmoTimer").Start();
	}

	public void OnSlowmoTimerTimeout()
	{
		Engine.TimeScale = 1;
		GetTree().Paused = true;
		_gameOverScreen.Visible = true;

		string winnerText;
		
		if (_winner.PlayerID == 0)
		{
			winnerText = $"Player one wins round {DataManager.Instance.CurrentRound} of {DataManager.Instance.BestOf}!";
			DataManager.Instance.P1WinCount++;
		}
		else
		{
			winnerText = $"Player two wins round {DataManager.Instance.CurrentRound}!";
			DataManager.Instance.P2WinCount++;
		}
		
		_gameOverScreen.UpdateWinnerText(winnerText);
	}
}
