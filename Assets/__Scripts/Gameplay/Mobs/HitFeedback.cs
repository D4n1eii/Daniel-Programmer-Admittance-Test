using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    private Health _health;
    private EffectCoordinator _effects;

    private void Awake()
    {
        _health = GetComponent<Health>();
        Debug.Log(_health.name);
        _effects = transform.parent.GetComponentInChildren<EffectCoordinator>();
    }

    private void OnEnable() {
        _health.Damaged += _effects.TriggerEffects;
    }
    private void OnDisable() => _health.Damaged -= _effects.TriggerEffects;
}