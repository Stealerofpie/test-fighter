using Godot;

public abstract class PlayerState : IState
{
    protected readonly Player Player;
    protected readonly Timer CooldownTimerGlobal;
    protected readonly Timer CooldownTimerA;
    protected readonly Timer CooldownTimerX;
    protected readonly Timer CooldownTimerB;
    protected readonly Timer CooldownTimerY;
    protected readonly Node2D Pivot;

    private bool _prevX = false;
    private bool _prevY = false;
    private bool _prevB = false;

    protected PlayerState(Player player)
    {
        Player = player;
        CooldownTimerGlobal = player.GetNode<Timer>("CooldownGlobal");
        CooldownTimerA = player.GetNode<Timer>("CooldownA");
        CooldownTimerX = player.GetNode<Timer>("CooldownX");
        CooldownTimerB = player.GetNode<Timer>("CooldownB");
        CooldownTimerY = player.GetNode<Timer>("CooldownY");
        Pivot = player.Pivot;
    }

    // IState interface
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Pause() { }
    
    public virtual void Resume()
    {
        Player.XNegSoundPlayed = true;
        Player.YNegSoundPlayed = true;
        Player.BNegSoundPlayed = true;
    }
    
    public virtual void Update(double delta)
    {
        Player.MoveAndSlide();

        // Determine whether attack buttons have been released this frame and make sound available again
        
        bool currentX = Player.XNegSoundPlayed && !Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.X);

        if (_prevX == true && currentX == false)
            Player.XNegSoundPlayed = false;

        _prevX = currentX;

        bool currentY = Player.YNegSoundPlayed && !Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.Y);

        if (_prevY == true && currentY == false)
            Player.YNegSoundPlayed = false;

        _prevY = currentY;
        
        bool currentB = Player.BNegSoundPlayed && !Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.B);

        if (_prevB == true && currentB == false)
            Player.BNegSoundPlayed = false;

        _prevB = currentB;
    }

    // Shared helper methods
    protected void ApplyGravity(double delta)
    {
        Vector2 velocity = Player.Velocity;

        // Add the gravity.
        if (!Player.IsOnFloor())
        {
            velocity += Player.GetGravity() * (float)delta;
        }

        Player.Velocity = velocity;
    }

    protected bool CheckForJump()
    {
        return Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.A) &&
               Player.IsOnFloor() &&
               Player.JumpAvailable;
    }

    protected bool CheckForAttackX()
    {
        return Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.X) &&
            Player.Abilities.AssignedX != null &&
            Player.Abilities.AssignedX is not AttackNull &&
            CooldownTimerX.TimeLeft == 0 &&
            CooldownTimerGlobal.TimeLeft == 0;
    }

    protected bool CheckForAttackB()
    {
        return Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.B) &&
            Player.Abilities.AssignedB != null &&
            Player.Abilities.AssignedB is not AttackNull &&
            CooldownTimerB.TimeLeft == 0 &&
            CooldownTimerGlobal.TimeLeft == 0;
    }

    protected bool CheckForAttackY()
    {
        return Input.IsJoyButtonPressed(Player.PlayerID, JoyButton.Y) &&
            Player.Abilities.AssignedY != null &&
            Player.Abilities.AssignedY is not AttackNull &&
            CooldownTimerY.TimeLeft == 0 &&
            CooldownTimerGlobal.TimeLeft == 0;
    }

    protected void CheckAndAttackAll(PlayerState callingState)
    {
        if (CheckForAttackX())
            Player.StateManager.PushState(new AttackingState(Player, Player.Abilities.AssignedX, callingState));
        
        else if (!Player.XNegSoundPlayed)
        {
            SoundManager.Instance.PlaySoundWithTag(GD.Load<AudioStream>("res://Audio/Sound effects/Other/NegativeSound.mp3"), "negative");
            Player.XNegSoundPlayed = true;
        }

        
        if (CheckForAttackB())
            Player.StateManager.PushState(new AttackingState(Player, Player.Abilities.AssignedB, callingState));
        
        else if (!Player.BNegSoundPlayed)
        {
            SoundManager.Instance.PlaySoundWithTag(GD.Load<AudioStream>("res://Audio/Sound effects/Other/NegativeSound.mp3"), "negative");
            Player.BNegSoundPlayed = true;
        }
        
        if (CheckForAttackY())
            Player.StateManager.PushState(new AttackingState(Player, Player.Abilities.AssignedY, callingState));
        
        else if (!Player.YNegSoundPlayed)
        {
            SoundManager.Instance.PlaySoundWithTag(GD.Load<AudioStream>("res://Audio/Sound effects/Other/NegativeSound.mp3"), "negative");
            Player.YNegSoundPlayed = true;
        }
    }

    protected bool CheckForMovement()
    {
        var direction =  Player.GetJoyVector(Player.PlayerID, JoyAxis.LeftX, JoyAxis.LeftY);
        return Mathf.Abs(direction.X) > 0.2;
    }

    protected bool CheckForCrouch()
    {
        return Player.GetJoyVector(Player.PlayerID, JoyAxis.LeftY, JoyAxis.LeftY).Y > 0.2;
    }

    protected void HandleMovement(double delta)
    {
        // Get the input direction and handle the movement/deceleration.
        Vector2 direction = Player.GetJoyVector(Player.PlayerID, JoyAxis.LeftX, JoyAxis.LeftY);
        Vector2 velocity = Player.Velocity;

        if (direction != Vector2.Zero)
        {
            float targetVelocityX = direction.X * Player.Speed;

            if (Mathf.Abs(direction.X) > 0.2f)
            {
                // Accelerate smoothly toward input target speed
                velocity.X = Mathf.MoveToward(velocity.X, targetVelocityX, (float)(Player.Acceleration * delta));
            }
            else
            {
                // Decelerate smoothly to 0 when stick is released
                velocity.X = Mathf.MoveToward(velocity.X, 0, (float)(Player.Acceleration * delta));
            }

            // Change sprite direction based on input
            if (direction.X > 0)
            {
                Player.SetDirectionRight();
            }
            else if (direction.X < 0)
            {
                Player.SetDirectionLeft();
            }
        }
        else
        {
            // Decelerate towards zero on X axis if no input
            velocity.X = Mathf.MoveToward(Player.Velocity.X, 0, (float)(Player.Deceleration * delta));
        }

        // Check for movement effects and augment velocity here
        velocity = Player.StatusEffectManager.AugmentMovement(Player.GlobalPosition, velocity, delta);

        Player.Velocity = velocity;
    }
}