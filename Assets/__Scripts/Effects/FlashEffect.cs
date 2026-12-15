using System.Collections;
using UnityEngine;

public class FlashEffect : SpriteEffect
{
    [SerializeField] private float _flashDuration = 0.2f;
    private Coroutine _flashRoutine;

    public override void Trigger()
    {
        if (_targetRenderer == null) return;

        if (_flashRoutine != null) StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private void SetFlashState(bool flashed)
    {
        _targetRenderer.material.shader = flashed ? ShaderGUIText : ShaderSpritesDefault;
        _targetRenderer.color = Color.white;
    }

    private IEnumerator FlashCoroutine()
    {
        SetFlashState(true);
        yield return new WaitForSeconds(_flashDuration);
        SetFlashState(false);
        _flashRoutine = null;
    }


}