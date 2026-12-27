using Godot;

[GlobalClass]
public partial class AttackShoot : Attack
{
    public static readonly Vector2 RECOIL = new(-100, 0);
    public override AttackName Name => AttackName.Shoot;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Shoot;

    public AttackShoot()
    {
        Cooldown = 1f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/MagicWhoosh.mp3"), randomisePitch: true);
    }

    /// <summary>
    /// Attack action shoots a projectile. Currently not in use, Player's SpawnBullet method called from animation.
    /// </summary>
    /// <param name="attacker">The player shooting the projectile.</param>
    /// <param name="hurtbox">Hurtbox of victim player if applicable.</param>
    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        attacker.Knockback(RECOIL);
        attacker.SpawnBullet();
    }
}