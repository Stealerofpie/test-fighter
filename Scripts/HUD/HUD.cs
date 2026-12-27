using Godot;
using System;

public partial class HUD : Control
{
	[ExportGroup("Textures")]
	[Export] private TextureProgressBar _cooldownTop;
	[Export] private TextureProgressBar _cooldownRight;
	[Export] private TextureProgressBar _cooldownBottom;
	[Export] private TextureProgressBar _cooldownLeft;

	[ExportGroup("Player")]
	[Export] private bool _inverted = false;
	[Export] private Player _player;

	[ExportGroup("Children")]
	[Export] private HitContainer _hitContainer;

	public bool Inverted => _inverted;

	private Tween _cooldownTweenTop;
	private Tween _cooldownTweenRight;
	private Tween _cooldownTweenBottom;
	private Tween _cooldownTweenLeft;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_inverted)
			GetNode<VBoxContainer>("MarginContainer/VBoxContainer").SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		
		if (_player != null)
		{
			_player.HitsChanged += HitsChanged;
			_hitContainer.Initialize(_player);
		}
	}

	public override void _ExitTree()
	{
		if (_player != null)
			_player.HitsChanged -= HitsChanged;
		
		base._ExitTree();
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void StartGlobalCooldown(float duration)
	{
		GetNode<MarginContainer>("MarginContainer").GetNode<VBoxContainer>("VBoxContainer").GetNode<PlayerOneContainer>("PlayerOneContainer").GetNode<ButtonsTexture>("ButtonsTexture").StartCooldown(duration);
	}

	public void StartCooldownX(float duration) => StartIconCooldown(_cooldownLeft, _cooldownTweenLeft, duration);
	public void StartCooldownB(float duration) => StartIconCooldown(_cooldownRight, _cooldownTweenRight, duration);
	public void StartCooldownY(float duration) => StartIconCooldown(_cooldownTop, _cooldownTweenTop, duration);

	public void ResetCooldownX() => _cooldownLeft.Visible = false;
	public void ResetCooldownB() => _cooldownRight.Visible = false;
	public void ResetCooldownY() => _cooldownTop.Visible = false;

	private void StartIconCooldown(TextureProgressBar cooldownPos, Tween tweenPos, float duration)
	{
		// Reset progress bar
		cooldownPos.Value = 100;
		cooldownPos.Visible = true;

		// Kill any existing tween
		tweenPos?.Kill();

		// Stop here if duration is 0 (i.e. no timer for cooldown, other method used)
		if (duration == 0) return;
		
		// Animate the value
		tweenPos = CreateTween();
		tweenPos.TweenProperty(cooldownPos, "value", 0.0f, duration).SetTrans(Tween.TransitionType.Linear);

		// Hide when complete
		tweenPos.Finished += () =>
		{
			cooldownPos.Visible = false;
		};
	}
	
	private void HitsChanged(int playerID, int hits)
	{
		if (_player.PlayerID == playerID)
		{
			GetNode<MarginContainer>("MarginContainer").GetNode<VBoxContainer>("VBoxContainer").GetNode<HitContainer>("HitContainer").HitsChanged(hits);
		}
	}
}
