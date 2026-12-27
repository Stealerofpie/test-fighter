using Godot;

public class FreefallState : PlayerState
{
	public FreefallState(Player player) : base(player) { }

	public override void Enter()
	{
		// Set animation and recovery timer
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Jump));
	}

	public override void Exit()
	{
		
	}

	public override void Pause()
	{

	}

	public override void Resume()
	{
        if (Player.IsOnFloor())
		{
			Player.StateManager.PopState();
			return;
		}

		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Jump));

		base.Resume();
	}

	public override void Update(double delta)
	{
		CheckAndAttackAll(this);

		if (Player.IsOnFloor())
		{
			SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Movement/JumpLanding.wav"), randomisePitch: true);
			Player.StateManager.PopState();
			return;
		}
		
		ApplyGravity(delta);
		HandleMovement(delta);
		
        base.Update(delta);
    }
}
