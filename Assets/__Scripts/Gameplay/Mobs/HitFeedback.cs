using UnityEngine;

[RequireComponent(typeof(Health), typeof(EffectCoordinator))]
public class HitFeedback : MonoBehaviour
{
    private Health _health;
    private EffectCoordinator _effects;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _effects = GetComponent<EffectCoordinator>();
    }

    private void OnEnable() => _health.Damaged += _effects.TriggerEffects;
    private void OnDisable() => _health.Damaged -= _effects.TriggerEffects;
}