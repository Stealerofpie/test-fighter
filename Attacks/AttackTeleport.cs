using Godot;

[GlobalClass]
public partial class AttackTeleport : Attack
{
    public override AttackName Name => AttackName.Teleport;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.TeleportDown;

    private float TELEPORT_DISTANCE = 130;

    public AttackTeleport()
    {
        Cooldown = 8f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/TeleSound.mp3"), randomisePitch: true);
    }

    public override void Update(double delta)
    {
        // Override to lock gravity and movement
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    protected override void OnAnimationFinished(StringName animName)
    {
        // First animation finished
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.TeleportDown))
        {
            // Update player's position
            var pos = Player.GlobalPosition;
            pos.X += Player.PlayerDirection.X * TELEPORT_DISTANCE;
            Player.GlobalPosition = pos;

            // Set animation
            Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.TeleportUp));
        }
        
        // Second Animation finished
        else if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.TeleportUp))
        {
            Player.StateManager.QueuePop();
        }
    }
}