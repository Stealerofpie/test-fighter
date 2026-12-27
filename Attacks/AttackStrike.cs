using Godot;

[GlobalClass]
public partial class AttackStrike : Attack
{
    private const float STRIKE_TIME = 1;
    private const float STRIKE_SPEED = 200;

    public override AttackName Name => AttackName.Strike;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Strike;
    private Vector2 _knockbackForce = new(100, -60);
    private Vector2 _strikeVelocity = new(250, 0);

    private float _strikeTimer = 0;
    
    public AttackStrike()
    {
        Cooldown = 3f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/AttackGruntShort.mp3"), randomisePitch: true);
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchWhoosh.mp3"), randomisePitch: true);
        
        Player.Velocity = _strikeVelocity * Player.PlayerDirection;
    }

    public override void Update(double delta)
    {
        // Override to avoid movement - still apply gravity
        AttackingState.ApplyGravityFromAttackState(delta);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        if (_attackFinished) return;

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchBig.mp3"), randomisePitch: true);

        // Calculate direction from attacker to victim for knockback
        Vector2 hitDirection = (hurtbox.GlobalPosition - attacker.GlobalPosition).Normalized();

        // Deliver damage and knockback payload
        hurtbox.TakeHit(_knockbackForce, hitDirection);

        _attackFinished = true;
    }
}