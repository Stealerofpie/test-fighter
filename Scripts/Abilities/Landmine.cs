using Godot;
using System;

public partial class Landmine : Node2D
{
	[Export] private AnimationPlayer _animationPlayer;
	[Export] private Area2D _area2D;
	
	private Vector2 _knockbackForce = new(100, -100);
	private Player _player;
	private CollisionShape2D _collisionShape;
	private bool _exploded = false;

	public void InitialiseMine(Player player, Vector2 position)
	{
		_player = player;
		GlobalPosition = position;
		_collisionShape = _area2D.GetNode<CollisionShape2D>("CollisionShape2D");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_area2D.AreaEntered += OnAreaEntered;
		_animationPlayer.AnimationFinished += OnAnimationFinished;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Hurtbox hurtbox)
		{
			if (!_exploded && hurtbox.Player.PlayerID != _player.PlayerID)
			{
				SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/SmallExplosion.mp3"), randomisePitch: true);

				_animationPlayer.Play("explode");

				var direction = hurtbox.Player.GlobalPosition - GlobalPosition;
				hurtbox.Player.OnTakeHit(_knockbackForce, direction);
				hurtbox.SetFalling();

				_collisionShape.SetDeferred("Disabled", true);
				_exploded = true;
			}
		}
	}

	private void OnAnimationFinished(StringName animationName)
	{
		if ((string)animationName == "explode")
		{
			QueueFree();
		}
	}
}
