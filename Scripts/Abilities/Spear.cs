using Godot;
using System;

public partial class Spear : Node2D
{
	private const float SPEAR_SPEED = 300;
	private float _gravity = 600f;

	private Vector2 _direction = new(1, -0.6f);
	private Vector2 _velocity;
	private float _angle => new Vector2(-_velocity.X, -_velocity.Y).Angle();
	private Player _spearOwner;
	private bool _spearInitialised = false;

	private bool _spearHit = false;
	private bool _spearGrounded = false;
	private Vector2 _distanceToPlayer;
	private Vector2 _spearDirection;
	private Player _spearedPlayer;
	private CpuParticles2D _spearParticles;
	private Node2D _pivot;
	private CollisionShape2D _collisionShape;
	private Timer _cooldownTimer;

	public void InitialiseSpear(Vector2 direction, Player player, Timer cooldownTimer)
	{
		_direction = new Vector2(direction.X, _direction.Y);
		_spearOwner = player;
		_spearInitialised = true;

		_velocity = _direction.Normalized() * SPEAR_SPEED;
		Rotation = _angle;
		_spearHit = false;
		_distanceToPlayer = Vector2.Zero;
		_pivot = GetNode<Node2D>("Pivot");
		_spearParticles = _pivot.GetNode<CpuParticles2D>("SpearParticles");
		_collisionShape = _pivot.GetNode<Area2D>("Area2D").GetNode<CollisionShape2D>("CollisionShape2D");

		_pivot.GetNode<Area2D>("Area2D").BodyEntered += OnBodyEntered;
		_cooldownTimer = cooldownTimer;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_pivot.GetNode<Area2D>("Area2D").AreaEntered += OnAreaEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!_spearInitialised) return;

		if (_spearHit || _spearGrounded) return;

		// Spear flying
		float dt = (float)delta;

		// Apply gravity and move spear
		_velocity.Y += _gravity * dt;
		GlobalPosition += _velocity * dt;

		// Rotate spear appropriately
		if (_velocity != Vector2.Zero)
			Rotation = _angle;
	}

	private void ApplyGravity(double delta)
	{

	}

	// Collision detected
	private void OnAreaEntered(Area2D receivingArea)
	{
		if (receivingArea is Hurtbox box)
		{
			if (box.Player.PlayerID == _spearOwner.PlayerID)
			{
				// Collect spear if grounded
				if (_spearGrounded)
				{
					SpearCollected();

					SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Other/ItemPickup.mp3"), randomisePitch: true);

					QueueFree();
				}
			}
			else
			{
				// Spear has hit opponent or ground
				if (_spearHit || _spearGrounded) return;

				// Update variables
				_spearedPlayer = box.Player;
				_spearHit = true;
				_distanceToPlayer = _spearedPlayer.GlobalPosition - GlobalPosition;
				_spearDirection = _spearedPlayer.PlayerDirection;
				_spearParticles.Emitting = false;

				// Hit action
				if (_spearedPlayer.SpearHit(_distanceToPlayer, this))
				{
					// Reparent spear to the speared player
					//_collisionShape.SetDeferred("Disabled", true);
					CallDeferred(MethodName.Reparent, _spearedPlayer.Pivot, true);
					
					SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/StabSound.wav"), randomisePitch: true);
				}
				else
				{
					QueueFree();
				}
			}
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_spearHit) return;
		
		if (body is Platform platform)
		{
			// Spear has hit a platform
			_spearGrounded = true;
			SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/ArrowTwang.mp3"), randomisePitch: true);
		}
	}

	public void SpearCollected()
	{
		_cooldownTimer.WaitTime = 0.1;
		_cooldownTimer.Start();

		if (_cooldownTimer.Name == "CooldownX")
			_spearOwner.HUD.ResetCooldownX();
		else if (_cooldownTimer.Name == "CooldownY")
			_spearOwner.HUD.ResetCooldownY();
		else if (_cooldownTimer.Name == "CooldownB")
			_spearOwner.HUD.ResetCooldownB();
		else
			GD.Print("Cooldown timer not found");
	}
}
