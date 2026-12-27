using Godot;

[GlobalClass]
public partial class AttackTackle : Attack
{
    public override AttackName Name => AttackName.Tackle;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.FlyingHeadbutt;
    
    private readonly Vector2 _chargeVelocity = new(200, -75);
    
    private const float TACKLE_DURATION = 2f;
    private double _tackleTimer = 0;
    
    private bool _tackling = false;
    
    public AttackTackle()
    {
        Cooldown = 5f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Voice/AttackGruntShort.mp3"), randomisePitch: true);

        StartTackle();
    }

    public override void Exit()
    {
        base.Exit();
        
        // Reset variables
        _tackleTimer = 0;
        _tackling = false;
    }

    public override void Update(double delta)
    {
        AttackingState.ApplyGravityFromAttackState(delta);
        
        if (_tackling)
        {
            // Progress tackle timer
            _tackleTimer += delta;

            // Exit tackle when time up
            if (_tackleTimer >= TACKLE_DURATION)
            {
                Player.StateManager.QueuePop();
            }
        }
        else
        {
            // Exit state if on floor
            if (Player.IsOnFloor())
            {
                Player.StateManager.QueuePop();
            }
        }
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        if (_tackling) return;

        // Play sound
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchBig.mp3"), randomisePitch: true);

        // Impact on other player
        hurtbox.SetFalling(Player.PlayerDirection);
        hurtbox.Player.StatusEffectManager.AddStatusEffect(new EffectTackled(TACKLE_DURATION));
        
        _tackling = true;
        Player.Velocity = Vector2.Zero;
    }

    private void StartTackle()
    {
        // Set velocity
        Vector2 vel = _chargeVelocity;
        vel.X *= Player.PlayerDirection.X;
        Player.Velocity = vel;
    }
}