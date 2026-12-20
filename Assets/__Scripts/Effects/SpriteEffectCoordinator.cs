using UnityEngine;

public class EffectCoordinator : MonoBehaviour
{
    private SpriteEffect[] _effects;

    private void Awake()
    {
        _effects = GetComponents<SpriteEffect>();
    }

    public void TriggerEffects()
    {
        foreach (SpriteEffect effect in _effects)
            effect.Trigger();
    }

    public void TriggerEffects(Vector2 knockback)
    {
        foreach (SpriteEffect effect in _effects)
        {
            if (effect is IDirectionalEffect directional)
                directional.Trigger(knockback);
            else
                effect.Trigger();
        }
    }
}