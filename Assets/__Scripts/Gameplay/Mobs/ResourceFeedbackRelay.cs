using UnityEngine;

public class ResourceFeedbackRelay : MonoBehaviour
{
    [SerializeField] private VisualHitFeedback _visualFeedback;
    [SerializeField] private ResourceHealth _resourceHealth;

    private void OnEnable()
    {
        if (_visualFeedback == null || _resourceHealth == null) return;

        _resourceHealth.Damaged += HandleDamaged;
        _resourceHealth.Restored += HandleRestore;
        _resourceHealth.Depleted += HandleDepleted;
    }

    private void OnDisable()
    {
        if (_visualFeedback == null || _resourceHealth == null) return;

        _resourceHealth.Damaged -= HandleDamaged;
        _resourceHealth.Restored -= HandleRestore;
        _resourceHealth.Depleted -= HandleDepleted;
    }

    private void HandleDamaged()
    {
        _visualFeedback.PlayDepletedFeedback(); 
    }

    private void HandleRestore()
    {
        _visualFeedback.PlayHealingFeedback();
    }

    private void HandleDepleted()
    {
        _visualFeedback.PlayDeathFeedback();
    }
}
