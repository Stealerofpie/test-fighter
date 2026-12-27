using Godot;
using System;

public partial class Main : Node2D
{
	[Export] private RoundManager _roundManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		DataManager.Instance.CurrentRound++;
		
		var level = GD.Load<PackedScene>(DataManager.Instance.CurrentLevel).Instantiate<Node2D>();
		GetNode<Node2D>("Stage").AddChild(level);

		_roundManager.Initialise(level);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
