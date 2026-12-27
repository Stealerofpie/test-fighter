using Godot;

[GlobalClass]
public partial class AttackInvisibility : Attack
{
    public override AttackName Name => AttackName.Invisibility;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.TeleportDown;

    public AttackInvisibility()
    {
        Cooldown = 2f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        // Override to delay cooldown start
        InitialiseAttack(player, attackingState);
        InitialiseAnimation();
        InitialiseCooldownTimers();
        Player.SpawnSmoke();
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SmokePoof.wav"), randomisePitch: true);
    }

    public override void Update(double delta)
    {
        base.Update(delta);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    protected override void OnAnimationFinished(StringName animName)
    {
        // Animation finished
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.TeleportDown))
        {
            Player.StatusEffectManager.AddStatusEffect(new EffectInvisibility());

            StartCooldown();

            Player.StateManager.QueuePop();
        }
        
    }
}