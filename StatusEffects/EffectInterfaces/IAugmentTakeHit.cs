/// <summary>
/// Interface for a status effect that augments a player's AddHit() method.
/// </summary>
public interface IAugmentTakeHit
{
    /// <summary>
    /// Takes the original hit value and augments it accordingly.
    /// </summary>
    /// <param name="originalHitValue">The original hit value.
    /// <returns></returns>
    int AugmentHit(int originalHitValue);
}