using Godot;
using System;
using System.Collections.Generic;

public partial class HitContainer : HBoxContainer
{
	[Export] private PackedScene _hitIconScene;

	private Player _player;
	private List<TextureRect> _hitIcons = [];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public void Initialize(Player player)
	{
		_player = player;

		for (int i=0; i < _player.MaxHits; i++)
		{
			TextureRect icon = _hitIconScene.Instantiate<TextureRect>();
			_hitIcons.Add(icon);
			AddChild(icon);
		}

		/*foreach (Node child in GetChildren())
		{
			if (child is TextureRect icon)
			{
				_hitIcons.Add(icon);
			}
		}*/
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void HitsChanged(int hits)
	{
		// Loop through hit icons and set to active for each hit taken
		for (int i=0; i < _hitIcons.Count; i++)
		{
			if (hits > i)
			{
				_hitIcons[i].GetNode<AnimationPlayer>("AnimationPlayer").Play("active");
			}
			else
			{
				_hitIcons[i].GetNode<AnimationPlayer>("AnimationPlayer").Play("inactive");
			}
		}
	}
}
