using Godot;

public class JumpingState : PlayerState
{
	public JumpingState(Player player) : base(player) { }

	private bool _jumpStopped = false;
	public void StopJump() => _jumpStopped = true;
	private bool _doubleJumpUsed = false;
	private bool _jumpButtonReleased = false;
	
	public override void Enter()
	{
		StartJump(Player.JumpVelocity);
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Movement/JumpSound.wav"), randomisePitch: true);

		Player.LedgeHitboxShape.Disabled = false;
	}

	private void StartJump(float jumpVelocity)
	{
		Vector2 velocity = Player.Velocity;
		velocity.Y = jumpVelocity;
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Jump));
		Player.Velocity = velocity;
		Player.SpawnJumpParticles();
	}

	public void StartDoublejump()
	{
		_jumpStopped = false;
		SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Movement/JumpSound.wav"), randomisePitch: true);
		StartJump(Player.DoublejumpVelocity);
	}

	public override void Exit()
	{
		Player.LedgeHitboxShape.Disabled = true;
	}

	public override void Pause()
	{
		//Player.LedgeHitboxShape.SetDeferred("Disabled", true);
		Player.LedgeHitboxShape.Disabled = true;
	}

	public override void Resume()
	{
		if (Player.IsOnFloor())
		{
			Player.StateManager.PopState();
			return;
		}
		else
		{
			Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Jump));
			Player.LedgeHitboxShape.Disabled = false;
		}

		base.Resume();
	}

	public override void Update(double delta)
	{
		CheckAndAttackAll(this);

		if (Player.IsOnFloor())
		{
			Player.StateManager.PopState();
			SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Movement/JumpLanding.wav"), randomisePitch: true);
			return;
		}

		CheckJumpStopped();

		// Note jump button has been released
		if (!_jumpButtonReleased && !Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A)) _jumpButtonReleased = true;

		// Double jump if enabled
		if (Player.DoubleJumpEnabled && !_doubleJumpUsed && _jumpButtonReleased)
		{
			if (Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A))
			{
				StartDoublejump();
				_doubleJumpUsed = true;
			}
		}
		
		ApplyGravity(delta);
		HandleMovement(delta);
		base.Update(delta);
	}

	public void CheckJumpStopped()
	{
		if (Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A) || _jumpStopped) return;

		Vector2 velocity = Player.Velocity;
		
		if (velocity.Y > 0) return;

		velocity.Y *= 0.25f;
		Player.Velocity = velocity;
		_jumpStopped = true;
	}
}
