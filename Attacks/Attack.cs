using Godot;

[GlobalClass]
public abstract partial class Attack : Resource
{
    public abstract AnimationData.AnimationName AnimationName { get; }
    
    /// <summary>The attack's cooldown timer - if set to 0 it will be a permanent
    /// cooldown (either one use only or reset another way).</summary>
    public float Cooldown { get; protected set; }
    
    public abstract AttackName Name { get; }
    protected bool _attackFinished = false;

    public Player Player;
    protected AttackingState AttackingState;
    protected Timer CooldownTimerGlobal { get; private set; }
    protected Timer CooldownTimerA { get; private set; }
    protected Timer CooldownTimerX { get; private set; }
    protected Timer CooldownTimerB { get; private set; }
    protected Timer CooldownTimerY { get; private set; }

    public Attack() { }

    public abstract void AttackAction(Player attacker, Hurtbox hurtbox);

    public virtual void Enter(Player player, AttackingState attackingState)
    {
        InitialiseAttack(player, attackingState);
        InitialiseAnimation();
        InitialiseCooldownTimers();
        StartCooldown();
    }

    public virtual void Exit()
    {
        FinaliseAnimation();
        Player.CurrentAttack = new AttackNull();
    }

    public virtual void Pause() { }
    
    public virtual void Resume()
    {
        Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationName));
    }

    public virtual void Update(double delta)
    {
        AttackingState.ApplyGravityFromAttackState(delta);
        AttackingState.HandleMovementFromAttackState(delta);
    }

    /// <summary>
    /// Standard initialisation of variables
    /// </summary>
    protected void InitialiseAttack(Player player, AttackingState attackingState)
    {
        Player = player;
        AttackingState = attackingState;
        Player.CurrentAttack = this;
        _attackFinished = false;
    }

    /// <summary>
    /// Assigns the cooldown timers - called in base contructor, remember to call this if you override and need cooldown access.
    /// </summary>
    protected void InitialiseCooldownTimers()
    {
        CooldownTimerGlobal = Player.GetNode<Timer>("CooldownGlobal");
        CooldownTimerA = Player.GetNode<Timer>("CooldownA");
        CooldownTimerX = Player.GetNode<Timer>("CooldownX");
        CooldownTimerB = Player.GetNode<Timer>("CooldownB");
        CooldownTimerY = Player.GetNode<Timer>("CooldownY");
    }

    protected void StartCooldown()
    {
        Timer cooldownTimer;

        if (Player.Abilities.AssignedX.GetType() == GetType())
        {
            cooldownTimer = CooldownTimerX;
            Player.HUD.StartCooldownX(Cooldown);
        }
        else if (Player.Abilities.AssignedY.GetType() == GetType())
        {
            cooldownTimer = CooldownTimerY;
            Player.HUD.StartCooldownY(Cooldown);
        }
        else if (Player.Abilities.AssignedB.GetType() == GetType())
        {
            cooldownTimer = CooldownTimerB;
            Player.HUD.StartCooldownB(Cooldown);
        }
        else
        {
            GD.Print("No cooldown timer found");
            return;
        }

        // Start timer at cooldown value, unless value is 0 in which case a very long timer is set unil reset another way
        cooldownTimer.WaitTime = Cooldown != 0 ? Cooldown : 1000;
        cooldownTimer.Start();
    }

    //protected void InitialiseAnimation() => AttackingState.InitialiseAnimation();
    
    /// <summary>
	/// Sets and plays the attack's animation if applicable and subscribes to animation finished event.
	/// </summary>
	protected void InitialiseAnimation()
	{
		if (!Player.AnimationPlayer.HasAnimation(AnimationData.GetAnimation(AnimationName)))
		{
			GD.PrintErr($"No animation found with name: {AnimationName}");
			Player.StateManager.QueuePop();
			return;
		}

		Player.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationName));
		Player.AnimationPlayer.AnimationFinished += OnAnimationFinished;
	}

    /// <summary>
    /// Triggered by AnimationPlayer via signal when animation has concluded.
    /// </summary>
    /// <param name="animName">Name of the concluded animation.</param>
    protected virtual void OnAnimationFinished(StringName animName)
	{
		if (animName == (StringName)AnimationData.GetAnimation(AnimationName))
			Player.StateManager.QueuePop();
	}

    public void FinaliseAnimation()
	{
		Player.AnimationPlayer.AnimationFinished -= OnAnimationFinished;

		Player.ResetAnimationTexture();
	}
}