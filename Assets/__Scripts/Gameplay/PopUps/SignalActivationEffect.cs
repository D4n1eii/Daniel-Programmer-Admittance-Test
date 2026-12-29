using UnityEngine;

public class SignalActivationEffect : MonoBehaviour
{
    [SerializeField] private EffectCoordinator _effectCoordinator;
    [SerializeField] private FlashEffect _flashEffect;

    private void Awake()
    {
        if (_effectCoordinator == null)
            _effectCoordinator = GetComponentInChildren<EffectCoordinator>(true);

        if (_flashEffect == null)
            _flashEffect = GetComponentInChildren<FlashEffect>(true);
    }

    public void OnFlashWhite()
    {
        if (!isActiveAndEnabled)
            return;

        if (_flashEffect != null)
        {
            _flashEffect.Flash(Color.white);
            return;
        }

        _effectCoordinator?.RequestNonDirectionalEffect(EffectType.Flash);
    }

    public void OnFlashRed()
    {
        if (!isActiveAndEnabled)
            return;

        if (_flashEffect != null)
        {
            _flashEffect.Flash(Color.red);
            return;
        }

        _effectCoordinator?.RequestNonDirectionalEffect(EffectType.WindUpFlash);
    }
}
