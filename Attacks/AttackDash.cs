using Godot;

[GlobalClass]
public partial class AttackDash : Attack
{
    public override AttackName Name => AttackName.Dash;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.Jump;
    private const float DASH_DURATION = 0.3f;
    private const float DASH_SPEED = 250f;

    private double _dashTimer = 0;
    private Vector2 _dashDirection;

    public AttackDash()
    {
        Cooldown = 2f;
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    public override void Enter(Player player, AttackingState attackingState)
    {
        base.Enter(player, attackingState);

        // Calculate direction of dash
        Vector2 dir;
        dir.X = Input.GetJoyAxis(Player.PlayerID, JoyAxis.LeftX);
        dir.Y = Input.GetJoyAxis(Player.PlayerID, JoyAxis.LeftY);
        
        // If no direction (within deadzone) default to player's current direction
        if (Mathf.Abs(dir.X) > 0.2f || Mathf.Abs(dir.Y) > 0.2f)
        {
            _dashDirection =  dir.Normalized();
        }
        else
        {
            _dashDirection = Player.PlayerDirection;
        }
        
        _dashTimer = DASH_DURATION;

        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SimpleWhoosh.mp3"), randomisePitch: true);

        Player.SetDashParticles(true, dir);
    }

    public override void Exit()
    {
        base.Exit();

        // Exit velocity (zero for abrupt stop)
        Vector2 vel = Player.Velocity;
        vel = Vector2.Zero;
        Player.Velocity = vel;

        Player.SetDashParticles(false);
    }

    public override void Update(double delta)
    {
        Vector2 vel = Player.Velocity;

        if (_dashTimer > 0)
        {
            _dashTimer -= delta;
            vel = _dashDirection * DASH_SPEED;
        }
        else
        {
            Player.StateManager.QueuePop();
        }

        Player.Velocity = vel;
        _dashTimer -= delta;
    }
}