using Godot;

public class RunningState : PlayerState
{
    public RunningState(Player player) : base(player) { }
    
    public override void Enter()
    {
        Player.ResetAnimationTexture();
        Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Run));
    }

    public override void Exit()
    {
        
    }

    public override void Resume()
    {
        Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Run));
        base.Resume();
    }

    public override void Pause()
    {
        
    }

    public override void Update(double delta)
    {
        ApplyGravity(delta);
        HandleMovement(delta);
        
        if (!CheckForMovement())
            Player.StateManager.PopState();

        if (CheckForJump())
            Player.StateManager.PushState(new JumpingState(Player));

        if (!Player.IsOnFloor())
            Player.StateManager.PushState(new FreefallState(Player));

        CheckAndAttackAll(this);
        
        base.Update(delta);
    }
}