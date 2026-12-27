using Godot;

public class EffectShield : IStatusEffect, IAugmentTakeHit
{
    public string Name => "Shield";
    private Player _player;
    public bool EffectExpired { get; private set; } = false;

    private const float SHIELD_TIME = 4f;
    private double _shieldTimer = 0;

    public void OnApplied(Player player)
    {
        _player = player;
        _player.ToggleBubbleShield(true);
    }

    public void OnRemoved()
    {
        _player.ToggleBubbleShield(false);
    }

    public void Update(double delta)
    {
        if (EffectExpired) return;

        _shieldTimer += delta;
        
        if (_shieldTimer > SHIELD_TIME)
        {
            EffectExpired = true;
            SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/EnergyShield.mp3"), randomisePitch: true);
        }
    }

    public int AugmentHit(int hitValue)
    {
        if (hitValue > 0)
        {
            hitValue--;
            _player.BubbleShield.ShieldBurst();
            SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/EnergyShieldBreak.mp3"), randomisePitch: true);
            EffectExpired = true;
        }

        return hitValue;
    }
}