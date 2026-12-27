using Godot;
using System.Collections.Generic;

public partial class Camera2d : Camera2D
{
	[ExportGroup("Targets")]
	[Export] private Godot.Collections.Array<Node2D> _targets = new();

	[ExportGroup("Movement & Zoom")]
	[Export] private float _moveSpeed = 5.0f;
	[Export] private float _zoomSpeed = 5.0f;

	[ExportGroup("Zoom Limits")]
	[Export] private float _minZoom = 0.5f; // Zoomed OUT (views larger world area)
	[Export] private float _maxZoom = 3f; // Zoomed IN (views close-up area)
	[Export] private float _margin = 200.0f; // Extra margin/padding around players in pixels

	private float _shakeAmount = 0f;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        base._Ready();
		
		_rng.Randomize();
    }


	public override void _Process(double delta)
	{
		// Apply camera shake
		if (_shakeAmount > 0f)
        {
            // Apply random offset within current shake intensity
            Offset = new Vector2(
                _rng.RandfRange(-_shakeAmount, _shakeAmount),
                _rng.RandfRange(-_shakeAmount, _shakeAmount)
            );

            // Decay the shake strength over time
            _shakeAmount = Mathf.MoveToward(_shakeAmount, 0f, (float)delta * 30f);
        }
        else
        {
            Offset = Vector2.Zero;
        }

		// Clean up null or freed target references
		for (int i = _targets.Count - 1; i >= 0; i--)
		{
			if (_targets[i] == null || !IsInstanceValid(_targets[i]))
			{
				_targets.RemoveAt(i);
			}
		}

		if (_targets.Count == 0) return;

		if (_targets.Count == 0) return;

		float dt = (float)delta;

		// 1. Position the camera at the center of all targets
		Vector2 targetCenter = GetTargetsCenter();
		GlobalPosition = GlobalPosition.Lerp(targetCenter, dt * _moveSpeed);

		// 2. Adjust zoom based on target bounding box
		Vector2 targetZoom = CalculateTargetZoom();
		Zoom = Zoom.Lerp(targetZoom, dt * _zoomSpeed);
		//Zoom = new(Mathf.Round(tempZoom.X), Mathf.Round(tempZoom.Y));
	}

	private Vector2 GetTargetsCenter()
	{
		if (_targets.Count == 1)
			return _targets[0].GlobalPosition;

		Vector2 sum = Vector2.Zero;
		foreach (var target in _targets)
		{
			sum += target.GlobalPosition;
		}

		return sum / _targets.Count;
	}

	private Vector2 CalculateTargetZoom()
	{
		if (_targets.Count <= 1)
			return new Vector2(_maxZoom, _maxZoom);

		// Find bounding box encompassing all targets
		float minX = float.MaxValue, maxX = float.MinValue;
		float minY = float.MaxValue, maxY = float.MinValue;

		foreach (var target in _targets)
		{
			Vector2 pos = target.GlobalPosition;
			if (pos.X < minX) minX = pos.X;
			if (pos.X > maxX) maxX = pos.X;
			if (pos.Y < minY) minY = pos.Y;
			if (pos.Y > maxY) maxY = pos.Y;
		}

		// Width and height of bounding area + safety margin
		float boundingWidth = (maxX - minX) + (_margin * 2);
		float boundingHeight = (maxY - minY) + (_margin * 2);

		// Get viewport size to calculate required zoom scale ratio
		Vector2 viewportSize = GetViewportRect().Size;

		float zoomX = viewportSize.X / boundingWidth;
		float zoomY = viewportSize.Y / boundingHeight;

		// Take the smaller zoom value so BOTH horizontal and vertical axes fit inside viewport
		float desiredZoom = Mathf.Min(zoomX, zoomY);

		// Clamp between min (zoomed out max distance) and max (zoomed in min distance)
		desiredZoom = Mathf.Clamp(desiredZoom, _minZoom, _maxZoom);

		return new Vector2(desiredZoom, desiredZoom);
	}

	// Helper methods to manage targets dynamically from game logic
	public void AddTarget(Node2D target)
	{
		if (target != null && !_targets.Contains(target))
			_targets.Add(target);
	}

	public void RemoveTarget(Node2D target)
	{
		if (_targets.Contains(target))
			_targets.Remove(target);
	}

	public void AddTrauma(float amount)
	{
		_shakeAmount = Mathf.Clamp(_shakeAmount + amount, 0f, 25f);
	}
}
