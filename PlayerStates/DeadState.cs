using Godot;

public class DeadState : PlayerState
{
	public DeadState(Player player) : base(player) { }

	public override void Enter()
	{
		// Set animation and recovery timer
		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.Fall));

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
	}

	public override void Exit()
	{

	}

	public override void Pause()
	{

	}

	public override void Resume()
	{
		base.Resume();
	}

	public override void Update(double delta)
	{
		ApplyGravity(delta);
		base.Update(delta);
	}
}
