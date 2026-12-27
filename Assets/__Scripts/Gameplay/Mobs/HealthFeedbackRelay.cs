using UnityEngine;

public class HealthFeedbackRelay : MonoBehaviour
{
    [SerializeField] private VisualHitFeedback _visualFeedback;
    [SerializeField] private Health _health;

    private void OnEnable()
    {
        if (_visualFeedback == null) return;

        if (_health != null)
        {
            _health.Damaged += HandleDamaged;
            _health.RecoveredHealth += _visualFeedback.PlayHealingFeedback;
        }
    }

    private void HandleDamaged(Vector2 dir)
    {
        _visualFeedback.PlayDamageFeedback();
        _visualFeedback.PlayKnockbackFeedback(dir);
    }

    private void OnDisable()
    {
        if (_visualFeedback == null) return;

        if (_health != null)
        {
            _health.Damaged -= _visualFeedback.PlayKnockbackFeedback;
            _health.RecoveredHealth -= _visualFeedback.PlayHealingFeedback;
        }

    }
}
