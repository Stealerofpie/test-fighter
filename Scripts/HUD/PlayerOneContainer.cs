using Godot;
using System;

public partial class PlayerOneContainer : CenterContainer
{
	[Export] private HUD _HUD;

	private PlayerAbilities _abilities;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_abilities = _HUD.Inverted == false ? DataManager.Instance.CurrentAbilitiesP1 : DataManager.Instance.CurrentAbilitiesP2;

		if (_abilities.AssignedX is not AttackNull)
			GetNode<TextureRect>("ButtonsLeft").Visible = true;
		
		if (_abilities.AssignedA is not AttackNull)
			GetNode<TextureRect>("ButtonsBottom").Visible = true;
		
		if (_abilities.AssignedB is not AttackNull)
			GetNode<TextureRect>("ButtonsRight").Visible = true;
		
		if (_abilities.AssignedY is not AttackNull)
			GetNode<TextureRect>("ButtonsTop").Visible = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
