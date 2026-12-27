using Godot;
using System;

public partial class SpriteNode : Node2D
{
	[ExportGroup("Scene assets")]
	[Export] public PlayerCombat PlayerCombat { get; private set; }
	[Export] public CpuParticles2D WoundParticles { get; private set; }
	[Export] public CpuParticles2D DashParticles { get; private set; }
	[Export] public Marker2D FeetMarker { get; private set; }
	[Export] public CpuParticles2D ProjectileParticles { get; private set; }
	[Export] public BubbleShield BubbleShield { get; private set; }
	[Export] public CpuParticles2D FlyingHBChargeEffect { get; private set; }
	[Export] public CpuParticles2D FlyingHBParticles { get; private set; }
	[Export] public CpuParticles2D ForcePushParticles { get; private set; }

	private Player _player;
	private CollisionShape2D _collisionShapeStanding;
	private CollisionShape2D _collisionShapeProne;
	private CollisionShape2D _collisionShapeCrouch;

	public void Initialise(Player player, CollisionShape2D standing, CollisionShape2D prone, CollisionShape2D crouch)
	{
		_player = player;
		_collisionShapeStanding = standing;
		_collisionShapeProne = prone;
		_collisionShapeCrouch = crouch;

		PlayerCombat.GetNode<Hurtbox>("Hurtbox").Player = _player;
		PlayerCombat.GetNode<Hitbox>("Hitbox").Player = _player;
		GetNode<Node2D>("Pivot").GetNode<LedgeHitbox>("LedgeHitbox").Player = _player;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void SetCollisionShapeStanding()
	{
		_collisionShapeStanding.SetDeferred("disabled", false);
		_collisionShapeProne.SetDeferred("disabled", true);
		_collisionShapeCrouch.SetDeferred("disabled", true);
	}

	public void SetCollisionShapeProne()
	{
		_collisionShapeStanding.SetDeferred("disabled", true);
		_collisionShapeProne.SetDeferred("disabled", false);
		_collisionShapeCrouch.SetDeferred("disabled", true);
	}

	public void SetCollisionShapeCrouch()
	{
		_collisionShapeStanding.SetDeferred("disabled", true);
		_collisionShapeProne.SetDeferred("disabled", true);
		_collisionShapeCrouch.SetDeferred("disabled", false);
	}
}
