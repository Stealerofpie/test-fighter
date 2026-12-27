using Godot;

[GlobalClass]
public partial class AttackDoublejump : Attack
{
    public override AttackName Name => AttackName.DoubleJump;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.AttackNull;

    public AttackDoublejump()
    {
        Cooldown = 2f;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    public override void Enter(Player player, AttackingState attackingState)
    {
        // Override to avoid base enter method
        Player = player;
        AttackingState = attackingState;

        InitialiseCooldownTimers();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        Player.StateManager.PopState();
    }

    public override void Exit()
    {
        // Override to avoid base exit method
    }
        
}