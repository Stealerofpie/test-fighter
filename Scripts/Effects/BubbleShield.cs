using Godot;
using System;

public partial class BubbleShield : Node2D
{
	[Export] public PackedScene _shieldBurstParticles;
	[Export] public CpuParticles2D _emissionParticles;

	public void ShieldBurst()
	{
		ShieldBurstParticles particles = _shieldBurstParticles.Instantiate<ShieldBurstParticles>();
		GetTree().CurrentScene.AddChild(particles);
		particles.GlobalPosition = GlobalPosition;
		particles.Emitting = true;
	}

	public void SetEmitting(bool value)
	{
		_emissionParticles.Emitting = value;
		_emissionParticles.Restart();
	}
}
