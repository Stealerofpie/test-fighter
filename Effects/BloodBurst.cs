using Godot;
using System;

public partial class BloodBurst : GpuParticles2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Start emitting when spawned
		Emitting = true;

		// Delete when lifetime ends
		GetTree().CreateTimer(Lifetime).Timeout += QueueFree;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
