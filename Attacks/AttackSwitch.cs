using Godot;

[GlobalClass]
public partial class AttackSwitch : Attack
{
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.TeleportDown;

    public override AttackName Name => AttackName.Switch;

    public AttackSwitch()
    {
        Cooldown = 8;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/TeleSound.mp3"), randomisePitch: true);
    }

    protected override void OnAnimationFinished(StringName animName)
    {
        // Start switch
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.TeleportDown))
        {
            Player other = Player.RoundManager.PlayerOne.PlayerID == Player.PlayerID ? Player.RoundManager.PlayerTwo : Player.RoundManager.PlayerOne;

            var otherPos = other.GlobalPosition;
            other.GlobalPosition = Player.GlobalPosition;

            Player.GlobalPosition = otherPos;

            Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.TeleportUp));
        }
        // Switch ended
        else if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.TeleportUp))
        {
            Player.StateManager.QueuePop();
        }
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }
}