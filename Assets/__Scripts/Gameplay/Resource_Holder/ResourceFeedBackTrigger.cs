using UnityEngine;

public class ResourceFeedbackTrigger : MonoBehaviour
{
    [SerializeField] private ResourceHealth _resourceHealth;
    [SerializeField] private EffectCoordinator _effects;


    private void OnEnable()
    {
        if (_resourceHealth != null)
            _resourceHealth.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        if (_resourceHealth != null)
            _resourceHealth.Changed -= HandleChanged;
    }

    private void HandleChanged()
    {
        if (_effects == null || _resourceHealth == null) return;

        if (_resourceHealth.IsDepleted) return;

        _effects.RequestNonDirectionalEffect(EffectType.Flash);
        _effects.RequestNonDirectionalEffect(EffectType.Squash);
    }
}
