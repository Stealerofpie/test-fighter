using Godot;

[GlobalClass]
public partial class AttackDodge : Attack
{
    public override AttackName Name => AttackName.Dodge;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.DodgeStart;

    private double DODGE_TIME = 0.6;
    private double _dodgeTimer = 0;
    private bool _dodgeFinished = false;

    public AttackDodge()
    {
        Cooldown = 5f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        Player.Velocity = Vector2.Zero;

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/DodgeBreath.wav"), randomisePitch: true);
    }

    public override void Update(double delta)
    {
        // Override to lock gravity and movement
        Player.Velocity = Vector2.Zero;

        // Progress timer
        if (_dodgeFinished) return;

        _dodgeTimer += delta;

        // Finish dodge
        if (_dodgeTimer > DODGE_TIME)
        {
            Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.DodgeEnd));
            _dodgeFinished = true;
        }
    }

    public override void Exit()
    {
        base.Exit();

        _dodgeTimer = 0;
        _dodgeFinished = false;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    protected override void OnAnimationFinished(StringName animName)
    {
        // Move to middle animation
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.DodgeStart))
        {
            Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.DodgeMiddle));
        }
        
        // Dodge finished
        else if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.DodgeEnd))
        {
            Player.StateManager.QueuePop();
        }
        
    }
}