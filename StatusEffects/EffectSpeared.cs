using Godot;

public class EffectSpeared : IStatusEffect, IAugmentHitReset, IAugmentTakeHit
{
    public string Name => "Speared";
    private Player _player;
    private Spear _spear;
    public bool EffectExpired { get; private set; } = false;

    public EffectSpeared(Spear spear)
    {
        _spear = spear;
    }

    public void OnApplied(Player player)
    {
        _player = player;

        _player.AddHit(ignoreStatusEffects: true);
    }

    public void OnRemoved()
    {
        // Remove spear and hit
        _spear.QueueFree();
        _spear.SpearCollected();

        // Reset variables
        EffectExpired = false;
    }

    public void Update(double delta)
    {
        if (EffectExpired) return;
    }

    public int AugmentHitReset(int originalResetToValue)
    {
        return originalResetToValue + 1;
    }

    public int AugmentHit(int originalHitValue)
    {
        // Remove any speared effects when a further hit is received
        EffectExpired = true;
        return originalHitValue;
    }
}