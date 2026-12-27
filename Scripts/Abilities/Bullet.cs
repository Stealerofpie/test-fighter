using Godot;
using System;

public partial class Bullet : Node2D
{
	private float _bulletSpeed = 400f;
	private Vector2 _bulletDirection;
	
	public Player BulletShotBy { get; private set; }
	public Vector2 BulletDirection => _bulletDirection;

	public void SetDirection(Vector2 direction) => _bulletDirection = direction.Normalized();
	public void SetBulletShotBy(Player player) => BulletShotBy = player;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var pos = GlobalPosition;
		pos += _bulletDirection * _bulletSpeed * (float)delta;
		GlobalPosition = pos;
	}

	public void DestroyBullet()
	{
		QueueFree();
	}
}
