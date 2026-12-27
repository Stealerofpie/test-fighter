using Godot;

public class EffectSneezing : IStatusEffect
{
    public string Name => "Sneezing";
    private Player _player;
    public bool EffectExpired { get; private set; } = false;

    private const float DEFAULT_DURATION = 10f;
    private const float DEFAULT_INTERVALS = 2f;

    private readonly float _sneezeDuration;
    private readonly float _sneezeIntervals;

    private double _sneezeTimer = 0;
    private double _currentInterval = 0;

    public EffectSneezing(float sneezeDuration = DEFAULT_DURATION, float sneezeIntervals = DEFAULT_INTERVALS)
    {
        _sneezeDuration = sneezeDuration + 0.5f; // add 1 for buffer
        _sneezeIntervals = sneezeIntervals;
    }

    public void OnApplied(Player player)
    {
        _player = player;
    }

    public void OnRemoved()
    {
        // Reset variables
        EffectExpired = false;
        _sneezeTimer = 0;
    }

    public void Update(double delta)
    {
        // Progress timer
        _sneezeTimer += delta;
        _currentInterval += delta;

        if (EffectExpired) return;

        // Sneeze if interval is up
        if (_currentInterval >= _sneezeIntervals)
        {
            SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/Sneeze.mp3"), randomisePitch: true);
            _player.StateManager.QueuePush(new AnimationState(_player, AnimationData.AnimationName.Sneeze));
            _currentInterval -= _sneezeIntervals;
        }
        // End effect if duration expired
        else if (_sneezeTimer > _sneezeDuration)
        {
            EffectExpired = true;
        }
    }
}