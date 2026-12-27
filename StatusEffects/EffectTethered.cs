using System.Collections.Generic;
using Godot;

public class EffectTethered : IStatusEffect, IAugmentMovement
{
    public string Name => "Tethered";
    private Player _player;
    private Player _otherPlayer;
    public bool EffectExpired { get; private set; } = false;
    private bool _drawRope;

    private const float TETHER_TIME = 5;
    private const float TETHER_DISTANCE = 40;
    private const float ELASTICITY = 50f;
    private double _tetherTimer = 0;

    private List<Sprite2D> _ropeList = [];

    public EffectTethered(Player other, bool drawRope = false)
    {
        _otherPlayer = other;
        _drawRope = drawRope;
    }

    public void OnApplied(Player player)
    {
        _player = player;
    }

    public void OnRemoved()
    {
        ClearSegments();
    }

    public void Update(double delta)
    {
        if (EffectExpired) return;

        // Progress timer and exit when finshed
        _tetherTimer += delta;

        if (_tetherTimer > TETHER_TIME)
        {
            EffectExpired = true;
        }

        if (_drawRope) DrawRope();
    }

    private void DrawRope()
    {
        ClearSegments();

        // Draw tether between players
        var tree = _player.GetTree();
        Texture2D ropeTexture = GD.Load<Texture2D>("res://graphics/Abilities/HarpoonRope.png");
        float segmentLength = ropeTexture.GetSize().X;

        float distanceBetweenPlayers = _player.GlobalPosition.DistanceTo(_otherPlayer.GlobalPosition);
        Vector2 angleToPlayerVector = (_otherPlayer.GlobalPosition - _player.GlobalPosition).Normalized();
        float angleToPlayerRad = angleToPlayerVector.Angle();
        int ropeSegmentsRequired = Mathf.RoundToInt(distanceBetweenPlayers / segmentLength);

        // Add new segments
        for (int i = 0; i < ropeSegmentsRequired; i++)
        {
            Vector2 segmentPos = _player.GlobalPosition + (angleToPlayerVector * (i * segmentLength));

            Sprite2D ropeSprite = new Sprite2D()
            {
                Texture = ropeTexture,
                GlobalPosition = segmentPos,
                Rotation = angleToPlayerRad,
            };

            tree.CurrentScene.AddChild(ropeSprite);
            _ropeList.Add(ropeSprite);
        }
    }

    private void ClearSegments()
    {
        // Clear segments from previous frame
        foreach (var segment in _ropeList)
        {
            segment.QueueFree();
        }
        _ropeList.Clear();
    }

    public Vector2 AugmentMovement(Vector2 position, Vector2 velocity, double delta)
    {
        float distanceBetween = position.DistanceTo(_otherPlayer.GlobalPosition);

        if (distanceBetween >= TETHER_DISTANCE)
        {
            Vector2 inverseTether = (_otherPlayer.GlobalPosition - position).Normalized();

            float overextension = distanceBetween - TETHER_DISTANCE;
            
            velocity += inverseTether * (ELASTICITY * overextension * (float)delta);
        }

        return velocity;
    }
}