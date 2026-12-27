using Godot;

[GlobalClass]
public partial class AttackJab : Attack
{
    public override AttackName Name => AttackName.Jab;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Jab;
    private Vector2 _knockbackForce = new(75, 0);

    public AttackJab()
    {
        Cooldown = 1f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchWhoosh.mp3"), randomisePitch: true);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        if (_attackFinished) return;

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchSmall.mp3"), randomisePitch: true);

        // Calculate direction from attacker to victim for knockback
        Vector2 hitDirection = (hurtbox.GlobalPosition - attacker.GlobalPosition).Normalized();

        // Deliver damage and knockback payload
        hurtbox.TakeHit(_knockbackForce, hitDirection);

        _attackFinished = true;
    }
}