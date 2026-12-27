using Godot;

public partial class Player : CharacterBody2D
{
	[ExportGroup("Instance variables")]
	[Export] public int PlayerID { get; set; } = 0;
	[Export] public RoundManager RoundManager { get; set; }
	[Export] public HUD HUD { get; set; }

	[ExportGroup("Scene assets")]
	[Export] private PackedScene _bloodBurst;
	[Export] private PackedScene _bullet;
	[Export] private PackedScene _jumpParticles;
	[Export] public PackedScene SmokeCloud;
	[Export] public PackedScene SpearScene;

	[Signal] public delegate void HitsChangedEventHandler(int playerID, int hits);
	[Signal] public delegate void MaxHitsReachedEventHandler(int playerID);

	public PlayerCombat PlayerCombat;
	private CpuParticles2D _woundParticles;
	private CpuParticles2D _dashParticles;
	public Marker2D FeetMarker;
	private CpuParticles2D _projectileParticles;
	public BubbleShield BubbleShield;
	public CpuParticles2D FlyingHBChargeEffect;
	public CpuParticles2D FlyingHBParticles;
	public CpuParticles2D ForcePushParticles;

	public string CharacterName { get; private set; }

	public float GroundFriction { get; private set; }
	public int MaxHits { get; private set; }
	public int HitValue { get; private set; }

	public float Speed { get; private set; }
	public float Deceleration { get; private set; }
	public float Acceleration { get; private set; }
	public float JumpVelocity { get; private set; }
	public float DoublejumpVelocity { get; private set; }

	private CharacterData _characterData;

	public bool DoubleJumpEnabled { get; set; } = false;

	public StateManager StateManager { get; private set; }
	public StatusEffectManager StatusEffectManager { get; private set; }

	public SpriteNode _spriteNode;
	public AnimationPlayer AnimationPlayer;
	public Sprite2D Sprite;

	public Vector2 StartPos { get; set; }
	public Marker2D ProjectileSpawnPoint { get; private set; }
	public Node2D Pivot { get; private set; }
	public CollisionShape2D LedgeHitboxShape { get; private set; }

	public bool XNegSoundPlayed { get; set; } = true;
	public bool YNegSoundPlayed { get; set; } = true;
	public bool BNegSoundPlayed { get; set; } = true;

	private bool _jumpButtonWasPressed = false;
	public bool JumpAvailable { get; set; } = true;

	private Timer _hitTimer;
	public bool IsHitActive => _hitsTaken > 0;

	private int _hitsTaken = 0;
	public int HitsTaken => _hitsTaken;

	public void AddHit(bool ignoreTimer = false, bool ignoreStatusEffects = false)
	{
		int hitsToBeTaken = HitValue;

		// No action if blocked
		if (!ignoreStatusEffects && StatusEffectManager.CheckAndBreakShield(hitsToBeTaken) <= 0) return;

		// Check for effects that alter hit
		if (!ignoreStatusEffects) hitsToBeTaken = StatusEffectManager.CheckForHitAugment(hitsToBeTaken);

		_hitsTaken += hitsToBeTaken;
		EmitSignal(SignalName.HitsChanged, PlayerID, _hitsTaken);

		if (_hitsTaken >= MaxHits)
			EmitSignal(SignalName.MaxHitsReached, PlayerID);

		SetWoundParticles();

		if (!ignoreTimer) _hitTimer.Start();
	}

	public void RemoveHit()
	{
		if (_hitsTaken > 0)
			_hitsTaken--;
	}

	public void ResetHits()
	{
		int resetTo = 0;

		// Check for effects that alter reset value and action accordingly
		resetTo = StatusEffectManager.CheckForResetAugment(resetTo);

		_hitsTaken = Mathf.Max(0, resetTo);
		EmitSignal(SignalName.HitsChanged, PlayerID, _hitsTaken);

		if (_hitsTaken == 0)
			_woundParticles.Emitting = false;
	}

	public PlayerAbilities Abilities;

	public Attack CurrentAttack { get; set; }

	public Vector2 PlayerDirection
	{
		get
		{
			if (Sprite.FlipH)
				return Vector2.Right;
			else
				return Vector2.Left;
		}
	}

	public void SetDirectionLeft()
	{
		Sprite.FlipH = false;
		Pivot.Scale = new Vector2(1, 1);
	}

	public void SetDirectionRight()
	{
		Sprite.FlipH = true;
		Pivot.Scale = new Vector2(-1, 1);
	}

	/// <summary>
	/// Default constructor.
	/// </summary>
	public Player() { }

	public Player(PlayerAbilities abilities, CharacterData data)
	{
		Abilities = abilities;
		_characterData = data;
	}

	public override void _Ready()
	{
		// Load character from data
		LoadCharacterData();

		// Setup
		AnimationPlayer = _spriteNode.GetNode<AnimationPlayer>("AnimationPlayer");
		Sprite = _spriteNode.GetNode<Sprite2D>("SpriteSheet");
		StateManager = new StateManager(this);
		StatusEffectManager = new StatusEffectManager(this);
		PlayerCombat.SetupPlayerPort(PlayerID);
		CurrentAttack = new AttackNull();
		Pivot = _spriteNode.GetNode<Node2D>("Pivot");
		LedgeHitboxShape = Pivot.GetNode<Area2D>("LedgeHitbox").GetNode<CollisionShape2D>("LedgeHitShape");
		ProjectileSpawnPoint = Pivot.GetNode<Marker2D>("PlayerCombat/ProjectileSpawnPoint");
		_hitTimer = GetNode<Timer>("HitTimer");

		// Set abilities from singleton
		var pAbilities = PlayerID == 0 ? DataManager.Instance.CurrentAbilitiesP1 : DataManager.Instance.CurrentAbilitiesP2;
		if (pAbilities != null)
		{
			Abilities = pAbilities;
		}
		else
		{
			Abilities = new PlayerAbilities
			{
				AssignedA = new AttackStrike(),
				AssignedX = new AttackStrike(),
				AssignedY = new AttackStrike(),
				AssignedB = new AttackStrike(),
			};
		}

		// Set doublejump active if applicable
		if (Abilities.CheckAssigned(new AttackDoublejump()))
			DoubleJumpEnabled = true;

		base._Ready();
	}

	public override void _PhysicsProcess(double delta)
	{
		StateManager.Update(delta);
		StatusEffectManager.Update(delta);

		// Make jump available if button released
		if (_jumpButtonWasPressed && !Input.IsJoyButtonPressed(PlayerID, JoyButton.X))
		{
			JumpAvailable = true;
			_jumpButtonWasPressed = false;
		}

		// Reset to starting position if player falls out of bounds
		if (GlobalPosition.DistanceTo(StartPos) > 2000f)
			ResetPlayer();

		// Check if jump button was pressed
		if (Input.IsJoyButtonPressed(PlayerID, JoyButton.A))
		{
			_jumpButtonWasPressed = true;
			JumpAvailable = false;
		}

		// Add friction
		float floatDelta = (float)delta;

		if (IsOnFloor() && Velocity.X != 0)
		{
			var velocity = Velocity;

			// Subtracts a fixed units of speed per second down to 0
			velocity.X = Mathf.MoveToward(velocity.X, 0f, GroundFriction * floatDelta);

			Velocity = velocity;
		}
	}

	public static Vector2 GetJoyVector(int deviceId, JoyAxis xAxis, JoyAxis yAxis, float deadzone = 0.2f)
	{
		Vector2 raw = new(
			Input.GetJoyAxis(deviceId, xAxis),
			Input.GetJoyAxis(deviceId, yAxis)
		);

		float length = raw.Length();
		if (length < deadzone)
			return Vector2.Zero;

		// rescale so output ramps from 0 at the deadzone edge to 1 at full tilt
		float scaled = (length - deadzone) / (1f - deadzone);
		return raw.Normalized() * Mathf.Clamp(scaled, 0f, 1f);
	}

	public void ResetAnimationTexture()
	{
		// Find the default hFrames and vFrames for the RESET animation
		Animation baseAnimation = AnimationPlayer.GetAnimation("RESET");

		int textureIndex = baseAnimation.FindTrack("SpriteSheet:texture", Animation.TrackType.Value);
		int hTrackIndex = baseAnimation.FindTrack("SpriteSheet:hframes", Animation.TrackType.Value);
		int vTrackIndex = baseAnimation.FindTrack("SpriteSheet:vframes", Animation.TrackType.Value);

		// Reset to base texture
		if (textureIndex != -1 && baseAnimation.TrackGetKeyCount(textureIndex) > 0)
			Sprite.Texture = (Texture2D)baseAnimation.TrackGetKeyValue(textureIndex, 0);

		if (hTrackIndex != -1 && baseAnimation.TrackGetKeyCount(hTrackIndex) > 0)
		{
			Sprite.Hframes = (int)baseAnimation.TrackGetKeyValue(hTrackIndex, 0);
		}

		if (vTrackIndex != -1 && baseAnimation.TrackGetKeyCount(vTrackIndex) > 0)
		{
			Sprite.Vframes = (int)baseAnimation.TrackGetKeyValue(vTrackIndex, 0);
		}

		// Reset frame
		//Sprite.Hframes = 9;
		//Sprite.Vframes = 4;
		Sprite.Frame = 0;
	}

	public bool OnTakeHit(Vector2 knockbackForce, Vector2 knockbackDirection)
	{
		int hitValue = HitValue;

		// No action if blocked
		if (StatusEffectManager.CheckAndBreakShield(hitValue) <= 0) return false;

		// Check for other effects
		hitValue = StatusEffectManager.CheckForHitAugment(hitValue);

		// Apply hit and effects if damage occurred
		if (hitValue > 0)
		{
			Velocity = knockbackForce;
			SpawnBlood(knockbackDirection);
			AddHit();
		}

		return true;
	}

	public bool OnTakeHitNoKnock()
	{
		int hitValue = HitValue;

		// No action if blocked
		if (StatusEffectManager.CheckAndBreakShield(hitValue) <= 0) return false;

		// Check for other effects
		hitValue = StatusEffectManager.CheckForHitAugment(hitValue);

		// Apply hit and effects if damage occurred
		if (hitValue > 0)
			AddHit();

		return true;
	}

	/// <summary>
	/// Apply knockback to player without any damage.
	/// </summary>
	/// <param name="knockbackForce">Vector 2 representing the knockback</param>
	/// <param name="knockbackDirection">Optional Vector 2 representing the knockback direction; if omitted direction calculated
	/// based on player's current direction.</param>
	public void Knockback(Vector2 knockbackForce, Vector2? knockbackDirection = null)
	{
		Vector2 vel;

		if (knockbackDirection != null)
		{
			var dir = (Vector2)knockbackDirection;
			vel = new(knockbackForce.X * Mathf.Sign(dir.X), knockbackForce.Y);
		}
		else
		{
			vel = new(knockbackForce.X * Mathf.Sign(PlayerDirection.X), knockbackForce.Y);
		}

		Velocity = vel;
	}

	public bool OnTakeStun(Vector2 direction, double stunDuration)
	{
		// No action and return false if shielded
		if (StatusEffectManager.CheckAndBreakShield(HitValue) <= 0) return false;

		// Add blood and hit if not shielded
		SpawnBlood(direction);
		AddHit();

		return true;
	}

	public void ResetPlayer()
	{
		GlobalPosition = StartPos;
		StateManager.Reset();
		Velocity = Vector2.Zero;
	}

	public void SpawnBlood(Vector2 direction)
	{
		if (_bloodBurst != null)
		{
			var blood = _bloodBurst.Instantiate<GpuParticles2D>();

			// Attach blood to the current scene tree (world space) so it stays put if the player moves
			GetTree().CurrentScene.AddChild(blood);

			// Place it at the hurtbox impact point
			blood.GlobalPosition = GlobalPosition;

			// Orient the particle spray to match the hit direction
			blood.Rotation = direction.Angle();
		}
	}

	public void SpawnBullet()
	{
		if (_bullet != null)
		{
			var bullet = _bullet.Instantiate<Bullet>();

			if (Sprite.FlipH)
				bullet.SetDirection(Vector2.Right);
			else
				bullet.SetDirection(Vector2.Left);

			bullet.SetBulletShotBy(this);

			GetTree().CurrentScene.AddChild(bullet);

			bullet.GlobalPosition = ProjectileSpawnPoint.GlobalPosition;
		}

		Knockback(AttackShoot.RECOIL);
		_projectileParticles.Emitting = true;
	}

	public void HitTimerTimeout()
	{
		ResetHits();
	}

	private void SetWoundParticles()
	{
		if (!IsHitActive) return;

		_woundParticles.Emitting = true;

		// Light
		if (_hitsTaken == 1)
		{
			_woundParticles.Amount = 40;

		}

		// Medium
		else if (_hitsTaken == 2)
		{
			_woundParticles.Amount = 80;
		}

		// Heavy
		else if (_hitsTaken > 2)
		{
			_woundParticles.Amount = 200;
		}
	}

	public void SetFalling(Vector2? direction = null)
	{
		if (direction != null)
		{
			Vector2 dir = (Vector2)direction;
			var vel = Velocity;

			if (dir.X > 0)
				vel.X = 1;
			else
				vel.X = -1;

			Velocity = vel;
		}

		StateManager.QueuePush(new FallingState(this));
	}

	public void SetDead()
	{
		StateManager.QueuePush(new DeadState(this));
	}

	public void SetDashParticles(bool value, Vector2? direction = null)
	{
		// Update direction if supplied
		if (direction != null)
		{
			var newDir = _dashParticles.Direction;
			Vector2 dashDir = (Vector2)direction;

			newDir.Y = -dashDir.Y;

			_dashParticles.Direction = newDir;
		}

		// Start emission
		_dashParticles.Emitting = value;
	}

	public void SpawnJumpParticles()
	{
		var particles = _jumpParticles.Instantiate<JumpParticles>();
		particles.GlobalPosition = GlobalPosition;
		particles.Emitting = true;
		particles.GlobalPosition = FeetMarker.GlobalPosition;
		GetTree().CurrentScene.AddChild(particles);
	}

	public void ToggleBubbleShield(bool value)
	{
		BubbleShield.Visible = value;
		BubbleShield.SetEmitting(value);
	}

	public void ToggleFlyingHBChargeEffect(bool value)
	{
		if (value) FlyingHBChargeEffect.Restart();

		FlyingHBChargeEffect.Emitting = value;
	}

	public void ToggleFlyingHBParticles(bool value)
	{
		if (value) FlyingHBParticles.Restart();

		FlyingHBParticles.Emitting = value;
	}

	public void SpawnSmoke()
	{
		SmokeCloud cloud = SmokeCloud.Instantiate<SmokeCloud>();
		GetTree().CurrentScene.AddChild(cloud);

		cloud.GlobalPosition = GlobalPosition;
		cloud.Restart();
		cloud.Emitting = true;
	}

	public void SpawnSpear(Vector2 direction, Timer cooldownTimer)
	{
		Spear spear = SpearScene.Instantiate<Spear>();
		spear.GlobalPosition = ProjectileSpawnPoint.GlobalPosition;
		spear.InitialiseSpear(direction, this, cooldownTimer);
		GetTree().CurrentScene.AddChild(spear);
	}

	public bool SpearHit(Vector2 direction, Spear spear)
	{
		// No effect if blocked by shield
		if (StatusEffectManager.CheckAndBreakShield(HitValue) <= 0) return false;

		// Add blood and speared effect
		SpawnBlood(direction);
		StatusEffectManager.AddStatusEffect(new EffectSpeared(spear));
		return true;
	}

	public void PlatformCollisionEnabled(bool value)
	{
		GetNode<CollisionShape2D>("CollisionShapeStanding").SetDeferred("Disabled", value);
		//GetNode<CollisionShape2D>("CollisionShapeProne").Disabled = value;
		//GetNode<CollisionShape2D>("CollisionShapeCrouch").Disabled = value;
	}

	private void LoadCharacterData()
	{
		// Set character data from singleton		
		_characterData = PlayerID == 0 ? DataManager.Instance.CharacterDataP1 : DataManager.Instance.CharacterDataP2;

		if (_characterData == null)
			GD.Print("Character Data not loaded successfully.");

		// Load stats for selected character
		GroundFriction = _characterData.GroundFriction;
		MaxHits = _characterData.MaxHits;
		HitValue = _characterData.HitValue;

		Speed = _characterData.Speed;
		Deceleration = _characterData.Deceleration;
		Acceleration = _characterData.Acceleration;
		JumpVelocity = _characterData.JumpVelocity;
		DoublejumpVelocity = _characterData.DoublejumpVelocity;

		// Load SpriteNode for selected character
		if (_characterData.SpriteNodeScene != null)
		{
			PackedScene _spriteScene = _characterData.SpriteNodeScene;
			_spriteNode = _spriteScene.Instantiate<SpriteNode>();

			_spriteNode.Initialise(
				this,
				GetNode<CollisionShape2D>("CollisionShapeStanding"),
				GetNode<CollisionShape2D>("CollisionShapeProne"),
				GetNode<CollisionShape2D>("CollisionShapeCrouch")
			);

			AddChild(_spriteNode);
		}

		// Initialise scene assets
		PlayerCombat = _spriteNode.PlayerCombat;
		_woundParticles = _spriteNode.WoundParticles;
		_dashParticles = _spriteNode.DashParticles;
		FeetMarker = _spriteNode.FeetMarker;
		_projectileParticles = _spriteNode.ProjectileParticles;
		BubbleShield = _spriteNode.BubbleShield;
		FlyingHBChargeEffect = _spriteNode.FlyingHBChargeEffect;
		FlyingHBParticles = _spriteNode.FlyingHBParticles;
		ForcePushParticles = _spriteNode.ForcePushParticles;
	}
}
