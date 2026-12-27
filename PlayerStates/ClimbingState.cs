using Godot;

/// <summary>
/// Player state for climbing up onto a ledge if the player jumps into it.
/// </summary>
public class ClimbingState : PlayerState
{
    private const float CLIMB_DURATION = 0.35f;

    private Vector2 _startPos;
    private Vector2 _endPos;
    private Vector2 _playerGrabPoint;
    private Vector2 _ledgeGrabPoint;
    private Marker2D _feetMarker;
    private Tween _climbTween;
    private JumpingState _jumpState;

	public ClimbingState(Player player, Vector2 playerGrabPoint, Vector2 ledgeGrabPoint, Vector2 endPos, Marker2D feetMarker, JumpingState jumpingState = null) : base(player)
    {
        _startPos = player.GlobalPosition;
        _playerGrabPoint = playerGrabPoint;
        _ledgeGrabPoint = ledgeGrabPoint;
        _feetMarker = feetMarker;
        _jumpState = jumpingState;

        // Calculate end pos
        Vector2 difBetweenFeetandPos = feetMarker.GlobalPosition - player.GlobalPosition;
        _endPos = endPos - difBetweenFeetandPos;
    }
	
	public override void Enter()
	{
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Climb));

        // Snap player's grab point to ledge grab point
        Player.GlobalPosition += _ledgeGrabPoint - _playerGrabPoint;

        // Disable normal platform collision
        Player.PlatformCollisionEnabled(false);

        // Create the tween
        _climbTween = Player.CreateTween();
        _climbTween.SetParallel(true);
        _climbTween.TweenProperty(Player, "global_position", _endPos, CLIMB_DURATION)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Quad);
        
        _climbTween.Chain().TweenCallback(Callable.From(Player.StateManager.PopState));

	}

	public override void Exit()
	{
        Player.ResetAnimationTexture();
        Player.PlatformCollisionEnabled(true);
	}

	public override void Pause()
	{
		Player.PlatformCollisionEnabled(true);
        _climbTween.Kill();
        
        _jumpState?.StopJump();
	}

	public override void Resume()
	{
		Player.StateManager.QueuePop();
        base.Resume();
	}

	public override void Update(double delta)
	{
		base.Update(delta);
	}

}
