using System;
using Godot;

/// <summary>
/// Interface for a status effect that augments a player's movement.
/// </summary>
public interface IAugmentMovement
{
    /// <summary>
    /// Take the original vector of where the the player is moving from and velocity and augment as necessary.
    /// </summary>
    /// <param name="position">The position from last frame the player is moving from.</param>
    /// <param name="velocity">The velocity calculated without augmentation.</param>
    /// <returns></returns>
    Vector2 AugmentMovement(Vector2 position, Vector2 velocity, double delta);
}