using UnityEngine;

public class EffectCoordinator : MonoBehaviour
{
    private SpriteEffect[] _effects;


    private void Awake()
    {
        _effects = GetComponents<SpriteEffect>();
    }
    public void TriggerEffects(Vector2 knockback)
    {
        Debug.Log("Triggering effects for " + transform.parent.name);
        foreach (SpriteEffect effect in _effects)
        {
            Debug.Log(effect.name);

            if (effect is IDirectionalEffect directional)
                directional.Trigger(knockback);
            else
            {
                Debug.Log("Triggering nOrmally");
                effect.Trigger();
            }
        }
    }
}
