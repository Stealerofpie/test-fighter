using Godot;
using System.Collections.Generic;

public partial class Harpoon : Node2D
{
	private const float HARPOON_SPEED = 400;
	private const float HARPOON_DISTANCE = 180;

	[Export] private Texture2D _ropeTexture;
	[Export] private Marker2D _ropeMarker;
	[Export] private Area2D _area2D;

	private Vector2 _direction;
	private Vector2 _velocity;
	private Player _harpoonOwner;
	private Player _harpoonedPlayer;
	private bool _initialised = false;
	private Vector2 _startPos;
	private AttackHarpoon _attack;

	private bool _hit = false;
	public bool Pulling { get; set; } = false;
	private Node2D _pivot;

	private Stack<Sprite2D> _ropeStack = [];
	private float _ropeLength;
	private Vector2 _lastRopePos;

	public void Initialise(Vector2 direction, Player player, AttackHarpoon attackHarpoon)
	{
		_direction = direction;
		_startPos = player.GlobalPosition;
		_harpoonOwner = player;
		_attack = attackHarpoon;
		_initialised = true;

		_pivot = GetNode<Node2D>("Pivot");

		_area2D.AreaEntered += OnAreaEntered;

		SetDirection();

		_ropeLength = _ropeTexture.GetSize().X;

		AddRope(_ropeMarker.GlobalPosition);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (_hit)
		{
			if (Pulling)
			{
				// Update position (pulling spear)
				var prevPos = GlobalPosition;
				var newPos = prevPos - _direction * HARPOON_SPEED * (float)delta;
				GlobalPosition = newPos;

				// Update opponent position
				var distanceHarpoonMoved = newPos - prevPos;
				_harpoonedPlayer.GlobalPosition += distanceHarpoonMoved;

				// Remove rope as we go
				float distanceMoved = Mathf.Abs(newPos.X - _ropeStack.Peek().GlobalPosition.X);

				while (distanceMoved >= _ropeLength)
				{
					// Add rope segment after the last
					Vector2 segmentPos = _ropeStack.Peek().GlobalPosition;
					segmentPos.X += _ropeLength * _direction.X;
					RemoveRopeSegment();

					distanceMoved -= _ropeLength;
				}

				// End if other player has entered a different state
				if (_harpoonedPlayer.StateManager.CurrentState.GetType() != typeof(AnimationState))
				{
					QueueFree();
					ClearRopeStack();
					_harpoonOwner.StateManager.PopState();
				}
				// Otherwise end if spear returns to start point (or just in front of)
				else if (Mathf.Abs(_startPos.X - newPos.X) <= 7)
				{
					QueueFree();
					ClearRopeStack();
					_harpoonOwner.StateManager.PopState();
					_harpoonedPlayer.StateManager.QueuePop();
				}
			}
		}
		else
		{
			// Update position
			var prevPos = GlobalPosition;
			var newPos = prevPos + _direction * HARPOON_SPEED * (float)delta;
			GlobalPosition = newPos;

			// Add rope
			float distanceMoved = Mathf.Abs(newPos.X - _ropeStack.Peek().GlobalPosition.X);

			while (distanceMoved >= _ropeLength)
			{
				// Add rope segment after the last
				Vector2 segmentPos = _ropeStack.Peek().GlobalPosition;
				segmentPos.X += _ropeLength * _direction.X;
				AddRope(segmentPos);

				distanceMoved -= _ropeLength;
			}

			// Remove harpoon if reached end without hit
			if (Mathf.Abs(_startPos.X - newPos.X) > HARPOON_DISTANCE)
			{
				_attack.HarpoonMissed();
				ClearRopeStack();
				QueueFree();
			}
		}
	}

	private void OnAreaEntered(Area2D body)
	{
		if (body is Hurtbox box)
		{
			if (box.Player.PlayerID != _harpoonOwner.PlayerID)
			{
				_harpoonedPlayer = box.Player;

				// Blood and audio
				Vector2 bloodDirection = box.Player.GlobalPosition - GlobalPosition;
				_harpoonedPlayer.SpawnBlood(bloodDirection);
				SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Hit Impact/StabSound.wav"), randomisePitch: true);
				
				// Update variables, animation and set opponent to harpooned state
				_hit = true;
				_harpoonOwner.AnimationPlayer.Play(AnimationData.GetAnimation(AnimationData.AnimationName.HarpoonPull));
				_harpoonedPlayer.OnTakeHitNoKnock();
				_harpoonedPlayer.StateManager.QueuePush(new AnimationState(box.Player, AnimationData.AnimationName.Harpooned, ignoreGravity: true));
				
				// Set opponent direction to opposite of harpoon so they come to player facing them
				if (_direction.X > 0)
					_harpoonedPlayer.SetDirectionLeft();
				else
					_harpoonedPlayer.SetDirectionRight();
			}
		}
	}

	private void SetDirection()
	{
		if (_direction.X > 0)
		{
			GetNode<Sprite2D>("Sprite2D").FlipH = true;
			_pivot.Scale = new Vector2(-1, 1);
		}
	}

	private void AddRope(Vector2 position)
	{
		Sprite2D segment = new()
		{
			Texture = _ropeTexture,
			GlobalPosition = position
		};

		GetTree().CurrentScene.AddChild(segment);

		_ropeStack.Push(segment);
	}

	private void ClearRopeStack()
	{
		foreach (var segment in _ropeStack)
		{
			segment.QueueFree();
		}
		_ropeStack.Clear();
	}

	private void RemoveRopeSegment()
	{
		_ropeStack.Pop().QueueFree();
	}
}
