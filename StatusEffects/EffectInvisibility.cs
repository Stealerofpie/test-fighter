using Godot;

public class EffectInvisibility : IStatusEffect
{
    public string Name => "Invisibility";
    private Player _player;
    public bool EffectExpired { get; private set; } = false;

    private const float INVISIBILITY_TIMER = 3f;
    private double _invisTimer = 0;

    public void OnApplied(Player player)
    {
        _player = player;
        _player.Sprite.Visible = false;
    }

    public void OnRemoved()
    {
        // End invisibility
        _player.Sprite.Visible = true;
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SmokePoof.wav"), randomisePitch: true);
        _player.StateManager.QueuePush(new AnimationState(_player, AnimationData.AnimationName.TeleportUp));

        // Reset variables
        EffectExpired = false;
        _invisTimer = 0;
    }

    public void Update(double delta)
    {
        // Progress timer and end effect if time lapsed
        _invisTimer += delta;
        
        if (!EffectExpired && _invisTimer > INVISIBILITY_TIMER)
        {
            EffectExpired = true;
            _player.SpawnSmoke();
        }
    }
}