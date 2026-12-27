using Godot;

[GlobalClass]
public partial class AttackSpear : Attack
{
    public override AttackName Name => AttackName.Spear;
    public override AnimationData.AnimationName AnimationName => AnimationData.AnimationName.HoldSpear;

    private bool _buttonReleased = false;
    private JoyButton _assignedButton;
    private PlayerAbilities _playerAbilities;

    public AttackSpear()
    {
        Cooldown = 0;
    }

    public override void Enter(Player player, AttackingState attackingState)
    {
        //base.Enter(player, attackingState);
        InitialiseAttack(player, attackingState);
        InitialiseCooldownTimers();
        InitialiseAnimation();

        // Check player abilities to determine which button this ability is assigned to
        _assignedButton = JoyButton.Invalid;

        _playerAbilities = Player.PlayerID == 0 ? DataManager.Instance.CurrentAbilitiesP1 : DataManager.Instance.CurrentAbilitiesP2;

        _assignedButton = _playerAbilities.ButtonMap[AttackName.Spear];
    }

    public override void Exit()
    {
        base.Exit();

        _buttonReleased = false;
    }

    public override void Update(double delta)
    {
        AttackingState.ApplyGravityFromAttackState(delta);

        if (!_buttonReleased)
        {
            // Still holding
            if (Input.IsJoyButtonPressed(Player.PlayerID, _assignedButton))
            {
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
                SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/BambooWoosh.mp3"), randomisePitch: true);
                ThrowSpear();
                _buttonReleased = true;
            }
        }
    }

    /// <summary>
    /// Attack action throws a projectile. Currently not in use, Player's SpawnSpear method called from animation.
    /// </summary>
    /// <param name="attacker">The player shooting the projectile.</param>
    /// <param name="hurtbox">Hurtbox of victim player if applicable.</param>
    public override void AttackAction(Player attacker, Hurtbox hurtbox) { }

    private void ThrowSpear()
    {
        // Determine cooldown timer bound
        Timer cooldownTimer;
        if (_assignedButton == JoyButton.X) cooldownTimer = CooldownTimerX;
        else if (_assignedButton == JoyButton.Y) cooldownTimer = CooldownTimerY;
        else if (_assignedButton == JoyButton.B) cooldownTimer = CooldownTimerB;
        else if (_assignedButton == JoyButton.A) cooldownTimer = CooldownTimerA;
        else 
        {
            GD.Print("Cooldown timer not found");
            cooldownTimer = null;
        }

        Player.SpawnSpear(Player.PlayerDirection, cooldownTimer);
        Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.ThrowSpear));
    }

    protected override void OnAnimationFinished(StringName animName)
    {
        if (animName == (StringName)AnimationData.GetAnimation(AnimationData.AnimationName.ThrowSpear))
        {
            Player.StateManager.QueuePop();
            StartCooldown();
        }
    }
}