using Godot;

public class FallingState : PlayerState
{
	public FallingState(Player player) : base(player) { }

	private Timer _recoveryTimer;
	private bool _onFloor = false;

	public override void Enter()
	{
		// Set animation and recovery timer
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Fall));
		//Player.AnimationPlayer.CallDeferred("play", AnimationData.GetAnimation(AnimationData.AnimationName.Fall)); TO FIX ERROR?
		_recoveryTimer = Player.GetNode<Timer>("RecoveryTimer");
		_recoveryTimer.Start();

		// Face appropriate direction depending on direction
		if (Player.Velocity.X < 0)
		{
			Player.Sprite.FlipH = true;
			Pivot.Scale = new Vector2(-1, 1);
		}
		else if (Player.Velocity.X > 0)
		{
			Player.Sprite.FlipH = false;
			Pivot.Scale = new Vector2(1, 1);
		}

		_onFloor = false;
	}

	public override void Exit()
	{

	}

	public override void Pause()
	{

	}

	public override void Resume()
	{
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Fall));
		base.Resume();
	}

	public override void Update(double delta)
	{
		ApplyGravity(delta);
		base.Update(delta);

		// Determine whether player has landed whilst downed
		if (!_onFloor && Player.IsOnFloor())
		{
			SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Movement/JumpLandingHeavy.mp3"), randomisePitch: true);
			_onFloor = true;
		}
		else if (_onFloor && !Player.IsOnFloor())
		{
			_onFloor = false;
		}

		if (_recoveryTimer.TimeLeft > 0) return;

		if (Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A) ||
			Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.B) ||
			Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.X) ||
			Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.Y))
		{
			Player.StateManager.QueuePop();
		}
	}
}
