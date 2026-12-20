using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    private Health _health;
    private EffectCoordinator _effects;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _effects = transform.parent.GetComponentInChildren<EffectCoordinator>();
    }

    private void OnEnable()
    {
        _health.Damaged += OnDamaged;
        _health.RecoveredHealth += OnHealed;
    }

    private void OnDisable()
    {
        _health.Damaged -= OnDamaged;
        _health.RecoveredHealth -= OnHealed;
    }

    private void OnDamaged(Vector2 direction)
    {
        _effects.TriggerEffects(direction);
    }

    private void OnHealed()
    {
        _effects.TriggerEffects();
    }
}