public interface IStatusEffect
{
    string Name { get; }
    bool EffectExpired { get; }

    void OnApplied(Player player);
    void OnRemoved();

    void Update(double delta);
}