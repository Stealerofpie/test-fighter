using Godot;

[GlobalClass]
public partial class AttackHeadbutt : Attack
{
    public override AttackName Name => AttackName.Headbutt;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Headbutt;
    private const double STUN_DURATION = 2;
    private readonly Vector2 _knockbackForce = new(50, 300);

    public AttackHeadbutt()
    {
        Cooldown = 2f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/AttackGruntShort.mp3"), randomisePitch: true);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        // Calculate direction from attacker to victim for stun direction
        Vector2 hitDirection = (hurtbox.GlobalPosition - attacker.GlobalPosition).Normalized();

        // Scale knockback direction X based on attacker orientation
		Vector2 finalKnockback = new (_knockbackForce.X * Mathf.Sign(hitDirection.X), _knockbackForce.Y);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchBig.mp3"), randomisePitch: true);

        // Deliver damage and stun opponent
        if (hurtbox.Player.OnTakeStun(hitDirection, STUN_DURATION))
        {
            hurtbox.Player.Knockback(finalKnockback);
            hurtbox.SetFalling(hitDirection);
        }
        
    }
}