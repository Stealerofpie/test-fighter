/// <summary>
/// Interface for a status effect that augments a player's ResetHits() method.
/// </summary>
public interface IAugmentHitReset
{
    /// <summary>
    /// Takes the original value that a player's hits would be reset to (usually 0) and augments it accordingly.
    /// </summary>
    /// <param name="originalResetToValue">The original value the hits would be reset to (usually 0)</param>
    /// <returns></returns>
    int AugmentHitReset(int originalResetToValue);
}