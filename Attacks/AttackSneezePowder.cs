using Godot;

[GlobalClass]
public partial class AttackSneezePowder : Attack
{
    public override AttackName Name => AttackName.SneezePowder;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.ForcePush;

    private const float SNEEZE_DURATION = 8;

    public AttackSneezePowder()
    {
        Cooldown = 5f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/BlowAir.mp3"), randomisePitch: true);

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

        // Apply sneezing status
        hurtbox.Player.StatusEffectManager.AddStatusEffect(new EffectSneezing(SNEEZE_DURATION));

        _attackFinished = true;
    }
}