using Godot;

[GlobalClass]
public partial class AttackKick : Attack
{
    public override AttackName Name => AttackName.Kick;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Kick;
    private Vector2 _knockbackForce = new(200, -100);
    private float verticalChange = -40;

    public AttackKick()
    {
        Cooldown = 3f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchWhoosh.mp3"), randomisePitch: true);
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/Hyaa.mp3"), randomisePitch: true);

        AttackingState.StopJump();
        
        var vel = Player.Velocity;
        vel.Y = verticalChange;
        Player.Velocity = vel;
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
            hurtbox.Player.SetFalling();
        }
    }
}