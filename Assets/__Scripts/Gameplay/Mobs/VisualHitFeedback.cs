using UnityEngine;

public class VisualHitFeedback : MonoBehaviour
{
    [SerializeField] private EffectCoordinator _effectCoordinator;

    public void PlayDamageFeedback()
    {
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Flash);
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Squash);
    }

    public void PlayKnockbackFeedback(Vector2 direction)
    {
        _effectCoordinator.RequestDirectionalEffect(EffectType.Shove, direction);
    }

    public void PlayDepletedFeedback()
    {
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Flash);
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Squash);

    }

    public void PlayHealingFeedback()
    {
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Flash);
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.Squash);
    }

    public void PlayDeathFeedback()
    {
        // Request whichever effects you want for death.
    }
}