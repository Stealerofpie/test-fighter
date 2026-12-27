using Godot;
using System;

public partial class ButtonsTexture : TextureRect
{
	[Export] private TextureProgressBar _cooldownSweep;
	[Export] private Label _cooldownText;

	private Tween _cooldownTween;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void StartCooldown(float duration)
	{
		// Reset progress bar
		_cooldownSweep.Value = 100;
		_cooldownSweep.Visible = true;

		// Kill any existing tween
		_cooldownTween?.Kill();
		_cooldownTween = CreateTween();

		// Animate the value
		_cooldownTween.TweenProperty(_cooldownSweep, "value", 0.0f, duration).SetTrans(Tween.TransitionType.Linear);

		// Hide when complete
		_cooldownTween.Finished += () =>
		{
			_cooldownSweep.Visible = false;
		};
	}
}
