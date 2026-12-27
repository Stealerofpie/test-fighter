using Godot;

public class AttackingState : PlayerState
{
	private PlayerState _callingState;
	private Attack _attack;

	public void StopJump()
	{	
		if (_callingState != null && _callingState is JumpingState jumpingState)
			jumpingState.StopJump();
	}

	public AttackingState(Player player, Attack attack, PlayerState callingState) : base(player)
	{
		if (attack is AttackNull)
		{
			Player.StateManager.QueuePop();
			return;
		}

		_callingState = callingState;
		_attack = attack;
	}

	public override void Enter()
	{
		if (_attack is AttackNull) return;

		_attack.Enter(Player, this);
	}

	public override void Exit()
	{
		_attack.Exit();
	}

	public override void Pause()
	{
		_attack.Pause();
	}

	public override void Resume()
	{	
		_attack.Resume();
		base.Resume();
	}

	public override void Update(double delta)
	{
		_attack.Update(delta);

		if (_callingState != null && _callingState is JumpingState jumpingState)
			jumpingState.CheckJumpStopped();

		base.Update(delta);
	}

	public void ApplyGravityFromAttackState(double delta) => ApplyGravity(delta);
	public void HandleMovementFromAttackState(double delta) => HandleMovement(delta);
}
