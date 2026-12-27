using Godot;

[GlobalClass]
public partial class AttackNull : Attack
{
    public override AttackName Name => AttackName.Null;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.AttackNull;
    
    public AttackNull()
    {
        Cooldown = 2f;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }
}