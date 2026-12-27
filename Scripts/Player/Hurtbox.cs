using Godot;
using System;

public partial class Hurtbox : Area2D
{
	public Player Player { get; set; }

	public void TakeHit(Vector2 baseKnockback, Vector2 direction)
	{
		// Scale knockback direction X based on attacker orientation
		Vector2 finalKnockback = new (baseKnockback.X * Mathf.Sign(direction.X), baseKnockback.Y);

		Player.OnTakeHit(finalKnockback, direction);
	}

	public void TakeStun(Vector2 direction, double stunDuration)
	{
		Player.OnTakeStun(direction, stunDuration);
	}

	public void SetFalling(Vector2? direction = null)
	{
		Player.SetFalling(direction);
	}
}
