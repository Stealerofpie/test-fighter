using Godot;
using System;

public partial class FPSLabel : Label
{
	private float _timer = 0f;
	private float _worstFrameTimeMs = 0f;

	public override void _Process(double delta)
	{
		float frameTimeMs = (float)delta * 1000f;

		// Track the longest frame in the current 1-second window
		if (frameTimeMs > _worstFrameTimeMs)
		{
			_worstFrameTimeMs = frameTimeMs;
		}

		_timer += (float)delta;
		if (_timer >= 1.0f) // Update display once per second
		{
			double currentFps = Engine.GetFramesPerSecond();
			float OnePercentLowFps = 1000f / Mathf.Max(_worstFrameTimeMs, 0.001f);

			Text = $"FPS: {currentFps}";

			_worstFrameTimeMs = 0f;
			_timer = 0f;
		}
	}
}
