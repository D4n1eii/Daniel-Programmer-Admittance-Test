using UnityEngine;

public class VisualHitFeedback : MonoBehaviour
{
    [SerializeField] private EffectCoordinator _effectCoordinator;

    public void PlayImpact()
    {
        _effectCoordinator?.TriggerEffects();
    }

    public void PlayDirectionalImpact(Vector2 direction)
    {
        _effectCoordinator.TriggerEffects(direction);
    }

    public void PlayRestore()
    {
        _effectCoordinator?.TriggerEffects();
    }

    public void PlayDepleted()
    {
        _effectCoordinator?.TriggerEffects();
    }


}