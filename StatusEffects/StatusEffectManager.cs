using System;
using System.Collections.Generic;
using Godot;

public class StatusEffectManager
{
    private Player _player;

    /// <summary>
    /// List for effects - DO NOT ALTER DIRECTLY - Use AddStatusEffect() and RemoveStatusEffect()
    /// </summary>
    private readonly List<IStatusEffect> _activeEffects = [];

    private readonly Queue<IStatusEffect> _removeQueue = [];
    public void QueueRemoveEffect(IStatusEffect effect) => _removeQueue.Enqueue(effect);

    public StatusEffectManager(Player player)
    {
        _player = player;
    }

    public void Update(double delta)
    {
        // Remove any effects queued for removal
        while (_removeQueue.Count > 0)
        {
            RemoveStatusEffect(_removeQueue.Dequeue());
        }

        // Update active effects
        for (int i = 0; i < _activeEffects.Count; i++)
        {
            _activeEffects[i].Update(delta);

            if (_activeEffects[i].EffectExpired)
                RemoveStatusEffect(_activeEffects[i]);
        }
    }

    public void AddStatusEffect(IStatusEffect effect)
    {
        effect.OnApplied(_player);
        _activeEffects.Add(effect);
    }

    /// <summary>
    /// Removes one effect of the specified type.
    /// </summary>
    /// <param name="effect">The type of effect to be removed.</param>
    public void RemoveStatusEffect(IStatusEffect effect)
    {
        Type effectType = effect.GetType();

        // Iterate backwards so removing items doesn't throw off loop indices
        for (int i = _activeEffects.Count - 1; i >= 0; i--)
        {
            if (_activeEffects[i].GetType() == effectType)
            {
                _activeEffects[i].OnRemoved();
                _activeEffects.RemoveAt(i);
                return;
            }
        }
    }

    public int CheckForResetAugment(int resetTo)
    {
        foreach (IStatusEffect effect in _activeEffects)
		{
			if (effect is IAugmentHitReset augmentHitEffect)
			{
				resetTo = augmentHitEffect.AugmentHitReset(resetTo);
			}
		}
        
        return resetTo;
    }

    public int CheckForHitAugment(int hitValue)
    {
        foreach(IStatusEffect effect in _activeEffects)
		{
			if (effect is IAugmentTakeHit augmentHitEffect)
			{
				hitValue = augmentHitEffect.AugmentHit(hitValue);
			}
		}

        return hitValue;
    }

    public int CheckAndBreakShield(int hitValue)
    {
        foreach(IStatusEffect effect in _activeEffects)
        {
            if (effect is EffectShield shieldEffect)
            {
                hitValue = shieldEffect.AugmentHit(hitValue);
                return hitValue;
            }
        }

        return hitValue;
    }

    public Vector2 AugmentMovement(Vector2 position, Vector2 velocity, double delta)
    {
        foreach(IStatusEffect effect in _activeEffects)
        {
            if (effect is IAugmentMovement movementEffect)
            {
                velocity = movementEffect.AugmentMovement(position, velocity, delta);
            }
        }
        return velocity;
    }

    /// <summary>
    /// Removes all effects.
    /// </summary>
    public void ClearEffects()
    {
        for (int i = _activeEffects.Count; i <= 0; i--)
        {
            _activeEffects[i].OnRemoved();
            _activeEffects.RemoveAt(i);
        }
    }
}