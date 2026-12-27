using Godot;

[GlobalClass]
public partial class AttackForcePush : Attack
{
    public override AttackName Name => AttackName.ForcePush;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.ForcePush;
    private Vector2 _knockbackForce = new(250, -150);

    public AttackForcePush()
    {
        Cooldown = 4f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/ForcePush.wav"), randomisePitch: true);

        Player.ForcePushParticles.Restart();
        Player.ForcePushParticles.Emitting = true;
    }

    public override void Update(double delta)
    {
        // Override to avoid gravity / movement
        Player.Velocity = Vector2.Zero;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        if (_attackFinished) return;

        // Calculate direction from attacker to victim for knockback
        Vector2 hitDirection = (hurtbox.GlobalPosition - attacker.GlobalPosition).Normalized();

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SimpleWhoosh.mp3"), randomisePitch: true);

        // Deliver knockback payload
        hurtbox.Player.Knockback(_knockbackForce, hitDirection);

        _attackFinished = true;
    }
}