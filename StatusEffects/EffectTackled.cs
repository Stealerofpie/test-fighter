using Godot;

public class EffectTackled : IStatusEffect
{
    public string Name => "Tackled";
    private Player _player;
    public bool EffectExpired { get; private set; } = false;

    private readonly float _tackleDuration;
    private double _tackleTimer = 0;

    public EffectTackled(float tackleDuration)
    {
        _tackleDuration = tackleDuration;
    }

    public void OnApplied(Player player)
    {
        _player = player;
        _player.SetFalling();
    }

    public void OnRemoved()
    {
        
        // Reset variables
        EffectExpired = false;
        _tackleTimer = 0;
    }

    public void Update(double delta)
    {
        // Progress timer and end effect if time lapsed
        _tackleTimer += delta;
        
        if (!EffectExpired && _tackleTimer > _tackleDuration)
        {
            EffectExpired = true;
        }
    }
}