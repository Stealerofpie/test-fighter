using Godot;
using System;

public partial class ShieldBurstParticles : CpuParticles2D
{
	public void OnFinished()
	{
		QueueFree();
	}
}
