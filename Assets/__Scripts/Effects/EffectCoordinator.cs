using UnityEngine;

public class EffectCoordinator : MonoBehaviour
{
    [SerializeField] private IEffect[] _effects;
    [SerializeField] private IDirectionalEffect[] _directionalEffects;


    private void Awake()
    {
        _effects = GetComponents<IEffect>();
        _directionalEffects = GetComponents<IDirectionalEffect>();

    }
    public void TriggerEffects()
    {
        foreach (IEffect effect in _effects)
        {
            effect.Trigger();
        }
    }

    public void TriggerEffects(Vector2 knockback)
    {
        foreach (IEffect effect in _effects)
        {
            if (effect == null) continue;
            effect.Trigger();
        }

        foreach (IDirectionalEffect directional in _directionalEffects)
        {
            if (directional == null) continue;
            directional.Trigger(knockback);
        }
    }
}
