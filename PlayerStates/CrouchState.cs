using Godot;

public class CrouchState : PlayerState
{
	public CrouchState(Player player) : base(player) { }
	
	public override void Enter()
	{
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Crouch));
	}

	public override void Exit()
	{

	}

	public override void Pause()
	{
		
	}

	public override void Resume()
	{
		if (CheckForCrouch())
		{
			Player.ResetAnimationTexture();
			Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Crouch));
		}
		else
			Player.StateManager.QueuePop();
		
		base.Resume();
	}

	public override void Update(double delta)
	{
		ApplyGravity(delta);

		if (CheckForMovement())
			Player.StateManager.PushState(new RunningState(Player));
        else if (!CheckForCrouch())
            Player.StateManager.PushState(new IdleState(Player));

		if (CheckForJump())
			Player.StateManager.PushState(new JumpingState(Player));

		CheckAndAttackAll(this);

		base.Update(delta);
	}
}
