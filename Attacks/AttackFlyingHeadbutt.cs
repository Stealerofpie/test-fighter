using Godot;
using System.Linq;

[GlobalClass]
public partial class AttackFlyingHeadbutt : Attack
{
    public override AttackName Name => AttackName.FlyingHeadbutt;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.FlyingHeadbuttCharging;
    private JoyButton _assignedButton;
    private PlayerAbilities _playerAbilities;

    private readonly Vector2 _chargeVelocity = new(400, -150);
    private readonly Vector2 _reboundVelocity = new(-50, -100);
    private Vector2 _victimVelocity => new(Player.Velocity.X, -100);

    private const double MAX_CHARGE = 2;
    private double _currentCharge = 0;
    private double _chargePercentage => _currentCharge / MAX_CHARGE;

    private const double FLY_TIME = 0.2;
    private double _currentFlytime = 0;

    private bool _buttonReleased = false;
    private bool _flySlowed = false;

    public AttackFlyingHeadbutt()
    {
        Cooldown = 3f;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        InitialiseAttack(player, attackingState);
        InitialiseAnimation();
        InitialiseCooldownTimers();
        
        Player.ToggleFlyingHBChargeEffect(true);

        // Check player abilities to determine which button this ability is assigned to
        _assignedButton = JoyButton.Invalid;

        _playerAbilities = Player.PlayerID == 0 ? DataManager.Instance.CurrentAbilitiesP1 : DataManager.Instance.CurrentAbilitiesP2;

        _assignedButton = _playerAbilities.ButtonMap[AttackName.FlyingHeadbutt];

        SoundManager.Instance.PlaySoundWithTag(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/FBCharging.wav"), "HBCharging");
    }

    public override void Exit()
    {
        base.Exit();

        _currentCharge = 0;
        _currentFlytime = 0;
        Player.FlyingHBChargeEffect.Amount = 30;
        Player.ToggleFlyingHBChargeEffect(false);
        Player.ToggleFlyingHBParticles(false);
        _buttonReleased = false;
        _flySlowed = false;
    }

    public override void Update(double delta)
    {
        AttackingState.ApplyGravityFromAttackState(delta);

        if (!_buttonReleased)
        {
            // Still charging
            if (Input.IsJoyButtonPressed(Player.PlayerID, _assignedButton))
            {
                _currentCharge = Mathf.Min(_currentCharge += delta, MAX_CHARGE);

                // Change direction without movement if stick moved
                if (Mathf.Abs(Input.GetJoyAxis(Player.PlayerID, JoyAxis.LeftX)) > 0.2)
                {
                    if (Input.GetJoyAxis(Player.PlayerID, JoyAxis.LeftX) > 0)
                        Player.SetDirectionRight();
                    else
                        Player.SetDirectionLeft();
                }
            }
            // Button released
            else
            {
                SoundManager.Instance.StopSoundWithTag("HBCharging");
                SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/FHBRelease.mp3"), randomisePitch: true);
                StartFlying();
                _buttonReleased = true;
            }
        }
        else
        {
            // Flying
            _currentFlytime += delta;

            if (_currentFlytime > FLY_TIME)
            {
                // Exit attack if button pressed after a minimum time has elapsed
                if (Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A) ||
                Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.X) ||
                Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.Y) ||
                Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.B))
                {
                    Player.StateManager.QueuePop();
                    Player.Velocity = new(0, -100);
                }

                // Toggle off particles if movement has slowed
                if (!_flySlowed && Mathf.Abs(Player.Velocity.X) < 50)
                {
                    Player.ToggleFlyingHBParticles(false);
                    _flySlowed = true;
                }
            }
        }
    }

    public override void AttackAction(Player attacker, Hurtbox hurtbox)
    {
        // Play sound
        SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/PunchBig.mp3"), randomisePitch: true);

        // Impact on other player
        hurtbox.SetFalling(Player.PlayerDirection);
        hurtbox.TakeHit(_victimVelocity, Player.GlobalPosition);
        
        // Rebound to headbutting player
        var reboundVelocity = _reboundVelocity;
        reboundVelocity.X *= Player.PlayerDirection.X;
        Player.Velocity = reboundVelocity;

        // Exit attack
        Player.StateManager.QueuePop();
    }

    private void StartFlying()
    {
        // Set new animation
        string anim = AnimationData.GetAnimation(AnimationData.AnimationName.FlyingHeadbutt);

        if (Player.AnimationPlayer.HasAnimation(anim))
        {
            Player.AnimationPlayer.Play(anim);
        }
        else
        {
            GD.PrintErr($"No animation found with name: {anim}");
        }

        // Set velocity
        Vector2 vel = _chargeVelocity * (float)_chargePercentage;
        vel.X *= Player.PlayerDirection.X;
        Player.Velocity = vel;

        // Set effects
        Player.ToggleFlyingHBChargeEffect(false);
        Player.ToggleFlyingHBParticles(true);

        StartCooldown();
    }
}