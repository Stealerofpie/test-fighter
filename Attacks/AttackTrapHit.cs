using Godot;

[GlobalClass]
public partial class AttackTrapHit : Attack
{
    public override AttackName Name => AttackName.TrapHit;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Crouch;

    private static readonly PackedScene _landmineScene = GD.Load<PackedScene>("res://Scenes/Abilities/landmine.tscn");

    public AttackTrapHit()
    {
        Cooldown = 5f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Other/PlaceItem.mp3"), randomisePitch: true);

        SpawnTrap(player.FeetMarker.GlobalPosition);
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        
    }

    private void SpawnTrap(Vector2 position)
    {
        Landmine landmine = _landmineScene.Instantiate<Landmine>();

        Player.GetTree().CurrentScene.AddChild(landmine);
        landmine.InitialiseMine(Player, position);        
    }
}