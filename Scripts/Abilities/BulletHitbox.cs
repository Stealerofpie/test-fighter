using Godot;
using System;

public partial class BulletHitbox : Area2D
{
	[Export] Bullet _bullet;

	private Vector2 _knockbackForce = new(80, -50);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area2D receivingArea)
	{
		if (receivingArea is Hurtbox hurtbox)
		{	
			if (hurtbox.Player.PlayerID != _bullet.BulletShotBy.PlayerID)
			{
				SoundManager.Instance.PlaySound(GD.Load<AudioStream>("res://Audio/Sound effects/Ability Effects/MagicHit.wav"), randomisePitch: true);
				
				// Calculate direction from attacker to victim for knockback
				Vector2 hitDirection = _bullet.BulletDirection.Normalized();

				hurtbox.TakeHit(_knockbackForce, hitDirection);

				_bullet.DestroyBullet();
			}
		}
	}
}
