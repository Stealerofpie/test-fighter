using Godot;

[GlobalClass]
public partial class AttackTether : Attack
{
    private const float TETHER_DISTANCE = 80;
    private const float TETHER_TIME = 3;

    public override AttackName Name => AttackName.Tether;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.TetherThrow;

    private float _tetherTimer = 0;
    
    public AttackTether()
    {
        Cooldown = 3f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SimpleWhoosh.mp3"), randomisePitch: true);
        
    }

    public override void Update(double delta)
    {
        base.Update(delta);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        if (_attackFinished) return;

        if (hurtbox.Player.PlayerID != Player.PlayerID)
        {
            SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchSmall.mp3"), randomisePitch: true);
            ApplyTether(hurtbox.Player);
        }

        _attackFinished = true;
    }

    private void ApplyTether(Player other)
    {
        Player.StatusEffectManager.AddStatusEffect(new EffectTethered(other, drawRope: true));
        other.StatusEffectManager.AddStatusEffect(new EffectTethered(Player));
    }
}