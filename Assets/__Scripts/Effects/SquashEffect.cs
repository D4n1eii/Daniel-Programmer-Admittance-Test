using System.Collections;
using UnityEngine;

public class SquashEffect : SpriteEffect
{
    private float _currentTime = 0f;

    [SerializeField] private float _squashDuration = 0.2f;

    [SerializeField] private float _squashAmount = 0.35f;

    private Coroutine _squashRoutine;

    private Vector3 _baseScale;

    private Transform _spriteTransform;

    protected override void Awake()
    {
        if (_targetRenderer != null)
        {
            _baseScale = _targetRenderer.transform.localScale;
            _spriteTransform = _targetRenderer.transform;
        }
    }
    public override void Trigger()
    {
        if (!_targetRenderer) return;

        if (_squashRoutine != null) StopCoroutine(_squashRoutine);

        _squashRoutine = StartCoroutine(SquashCoroutine());

    }

    public IEnumerator SquashCoroutine()
    {
        
        Vector3 squashedScale = new Vector3(_baseScale.x * (1f + _squashAmount),_baseScale.y * (1f - _squashAmount),_baseScale.z);

        float elapsed = 0f;
        while (elapsed < _squashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _squashDuration);
            float wave = Mathf.Sin(t * Mathf.PI);
            _spriteTransform.localScale = Vector3.Lerp(_baseScale, squashedScale, wave);
            yield return null;
        }

        _spriteTransform.localScale = _baseScale;
        _squashRoutine = null;
    }



}
