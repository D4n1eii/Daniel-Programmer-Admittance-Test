using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public enum EffectType
{
    Flash,
    Shove,
    Squash,
    WindUpFlash
}
public class EffectCoordinator : MonoBehaviour
{
    [SerializeField] private List<EffectEntry> _effectEntries = new();
    Dictionary<EffectType, List<IEffectBase>> _effectLookUpDictionary;

    private void Awake()
    {
        _effectLookUpDictionary = new Dictionary<EffectType, List<IEffectBase>>();

        foreach (EffectEntry entry in _effectEntries)
        {
            if (entry.effect is not IEffectBase effect)
            {
                Debug.LogWarning($"Invalid effect assigned to {entry.effectType}", this);
                continue;
            }

            if (!_effectLookUpDictionary.TryGetValue(entry.effectType, out List<IEffectBase> effects))
            {
                effects = new List<IEffectBase>();
                _effectLookUpDictionary.Add(entry.effectType, effects);
            }
            effects.Add(effect);
        }



    }

    public void RequestNonDirectionalEffect(EffectType effectType)
    {

        if (!_effectLookUpDictionary.TryGetValue(effectType, out var effects))
            return;
        foreach (IEffectBase effect in effects)
        {
            if (effect is INonDirectionalEffect nonDirectionalEffect)
            {
                nonDirectionalEffect.Trigger();
            }
        }
               
    }
    public void RequestDirectionalEffect(EffectType effectType, Vector2 knockback)
    {
        if (!_effectLookUpDictionary.TryGetValue(effectType, out var effects))
            return;
        foreach (IEffectBase effect in effects)
        {
            if (effect is IDirectionalEffect directional)
            {
                directional.Trigger(knockback);
            }
        }
    }
}
