using Godot;
using System;

public partial class Hitbox : Area2D
{
	public Player Player { get; set; }
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area2D receivingArea)
	{
		if (receivingArea is Hurtbox hurtbox)
		{
			Player.CurrentAttack.AttackAction(Player, hurtbox);
		}
	}

}
