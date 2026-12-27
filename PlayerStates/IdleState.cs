using Godot;

public class IdleState : PlayerState
{
	public IdleState(Player player) : base(player) { }
	
	public override void Enter()
	{
		Player.ResetAnimationTexture();
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Idle));
	}

	public override void Exit()
	{

	}

	public override void Pause()
	{
		
	}

	public override void Resume()
	{
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Idle));
		base.Resume();
	}

	public override void Update(double delta)
	{
		ApplyGravity(delta);

		if (CheckForMovement())
			Player.StateManager.PushState(new RunningState(Player));
		else if (CheckForCrouch())
			Player.StateManager.PushState(new CrouchState(Player));

		if (CheckForJump())
			Player.StateManager.PushState(new JumpingState(Player));

		CheckAndAttackAll(this);

		base.Update(delta);
	}
}
