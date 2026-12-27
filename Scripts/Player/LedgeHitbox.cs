using Godot;
using System;

public partial class LedgeHitbox : Area2D
{
	[Export] private Marker2D _grabPoint;
	[Export] private Marker2D _feetMarker;

	public Player Player { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is LedgeArea ledge)
		{
			if (Player.StateManager.CurrentState is JumpingState jumpingState)
			{
				Player.StateManager.QueuePush(new ClimbingState(
					Player, _grabPoint.GlobalPosition,
					ledge.LedgeMarker.GlobalPosition,
					ledge.TargetMarker.GlobalPosition,
					_feetMarker,
					jumpingState
				));
			}
			else
			{
				Player.StateManager.QueuePush(new ClimbingState(
					Player, _grabPoint.GlobalPosition,
					ledge.LedgeMarker.GlobalPosition,
					ledge.TargetMarker.GlobalPosition,
					_feetMarker
				));
			}
		}

	}
}
