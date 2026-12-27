using Godot;
using System;

public partial class SmokeCloud : CpuParticles2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Finished += OnFinished;
	}

	public void OnFinished()
	{
		QueueFree();
		GD.Print("Removed");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
