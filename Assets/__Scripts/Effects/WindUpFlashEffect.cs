using UnityEngine;

public class WindUpFlashEffect : FlashEffect
{
    [SerializeField] private Color _windUpColor = Color.red;
    protected override void Awake()
    {
        base.Awake();
        _flashColor = _windUpColor;
    }
}
