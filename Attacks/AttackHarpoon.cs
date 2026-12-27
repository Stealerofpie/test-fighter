using Godot;

[GlobalClass]
public partial class AttackHarpoon : Attack
{
    public override AttackName Name => AttackName.Harpoon;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.HarpoonThrow;

    private Harpoon _harpoon;

    public AttackHarpoon()
    {
        Cooldown = 5;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update(double delta)
    {
        // Override to avoid gravity / movement
        Player.Velocity = Vector2.Zero;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    private void ThrowHarpoon()
    {
        // Spawn and add to scene
        //var tree = (SceneTree)Engine.GetMainLoop();
        var tree = Player.GetTree();
        var harpoonScene = GD.Load<PackedScene>("res://Scenes/Abilities/harpoon.tscn");

        Harpoon harpoon = harpoonScene.Instantiate<Harpoon>();

        tree.CurrentScene.AddChild(harpoon);
        var spawnPos = Player.ProjectileSpawnPoint.GlobalPosition;
        harpoon.GlobalPosition = spawnPos;
        harpoon.Initialise(Player.PlayerDirection, Player, this);
        
        _harpoon = harpoon;

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/BambooWoosh.mp3"), randomisePitch: true);
    }

    protected override void OnAnimationFinished(StringName animName)
    {
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.HarpoonThrow))
        {
            ThrowHarpoon();
        }
        else if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.HarpoonPull))
        {
            _harpoon.Pulling = true;
        }
    }

    public void HarpoonMissed()
    {
        Player.StateManager.QueuePop();
    }
}