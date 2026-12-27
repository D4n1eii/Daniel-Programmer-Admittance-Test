using System.Collections;
using UnityEngine;

public class FlashEffect : SpriteEffect
{

    [SerializeField] protected Color _flashColor = Color.white;
    [SerializeField] protected float _flashDuration = 0.2f;

    protected Color _originalColor;

    protected Coroutine _flashRoutine;


    protected override void Awake()
    {
        base.Awake();

        if (_targetRenderer != null)
            _originalColor = _targetRenderer.color;
    }
    public override void Trigger()
    {
        if (_targetRenderer == null) return;

        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashCoroutine());
    }


    protected void SetFlashState(bool flashed)
    {
        if (flashed) {
            _targetRenderer.material.shader = ShaderGUIText;
            _targetRenderer.color = _flashColor;
        }
        else
        {
            _targetRenderer.material.shader = ShaderSpritesDefault;
            _targetRenderer.color = _originalColor;
        }
    }

    protected IEnumerator FlashCoroutine()
    {
        Debug.Log("Flash Coroutine");
        SetFlashState(true);
        yield return new WaitForSeconds(_flashDuration);
        SetFlashState(false);
        _flashRoutine = null;
    }


}