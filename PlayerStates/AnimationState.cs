using Godot;

/// <summary>
/// Player state used to play a simple animation and ignore input. Gravity applied by default but can be ignored.
/// </summary>
public class AnimationState : PlayerState
{
    private AnimationData.AnimationName _animationName;
    private bool _ignoreGravity;
    private bool _resumable;

	public AnimationState(Player player, AnimationData.AnimationName animationName, bool ignoreGravity = false, bool resumable = false) : base(player)
    {
        _animationName = animationName;
        _ignoreGravity = ignoreGravity;
        _resumable = resumable;
    }
	
	public override void Enter()
	{
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(_animationName));
        Player.AnimationPlayer.AnimationFinished += OnAnimationFinished;
        Player.Velocity = Vector2.Zero;
	}

	public override void Exit()
	{
        Player.ResetAnimationTexture();
        Player.AnimationPlayer.AnimationFinished -= OnAnimationFinished;
	}

	public override void Pause()
	{
		
	}

	public override void Resume()
	{
        if (_resumable)
        {
		    Player.AnimationPlayer.Play(AnimationData.GetAnimation(_animationName));
            base.Resume();
        }
        else
        {
            Player.StateManager.QueuePop();
        }
	}

	public override void Update(double delta)
	{
        if (!_ignoreGravity)
            ApplyGravity(delta);

		base.Update(delta);
	}

    private void OnAnimationFinished(StringName name)
    {
        // Exit state on completion of animation.
        if (name == (StringName)AnimationData.GetAnimation(_animationName))
        {
            Player.StateManager.QueuePop();
        }
    }
}
