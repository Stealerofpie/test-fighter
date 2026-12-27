using Godot;

[GlobalClass]
public partial class AttackShield : Attack
{
    public override AttackName Name => AttackName.Shield;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.AttackNull;
    
    public AttackShield()
    {
        Cooldown = 5f;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    public override void Enter(Player player, AttackingState attackingState)
    {
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/EnergyShield.mp3"), randomisePitch: true);

        // Override to avoid base enter method as no player animation
        Player = player;
        AttackingState = attackingState;

        InitialiseCooldownTimers();
        StartCooldown();

        Player.StatusEffectManager.AddStatusEffect(new EffectShield());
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