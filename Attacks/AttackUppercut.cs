using Godot;

[GlobalClass]
public partial class AttackUppercut : Attack
{
    public override AttackName Name => AttackName.Shoot;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Uppercut;
    private Vector2 _knockbackForce = new(60, -250);

    public AttackUppercut()
    {
        Cooldown = 3f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchWhoosh.mp3"), randomisePitch: true);
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/AttackGruntShort.mp3"), randomisePitch: true);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchBig.mp3"), randomisePitch: true);

        // Calculate direction from attacker to victim for knockback
        Vector2 hitDirection = (hurtbox.GlobalPosition - attacker.GlobalPosition).Normalized();

        // Scale knockback direction X based on attacker orientation
		Vector2 finalKnockback = new (_knockbackForce.X * Mathf.Sign(hitDirection.X), _knockbackForce.Y);

        // Deliver damage and knockback payload
        if (hurtbox.Player.OnTakeHit(finalKnockback, hitDirection))
        {
            hurtbox.SetFalling();
        }
    }
}