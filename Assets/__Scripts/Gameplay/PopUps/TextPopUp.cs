using System;
using System.Collections;
using TMPro;
using UnityEngine;

public enum PopUpType
{
    Damage,
    Healing,
    Axe,
    Hammer,
    Pickaxe,
}

public class TextPopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textMeshProGUI;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _scaleMultiplier = 2f;

    private Vector3 _baseScale;
    private Coroutine _animateRoutine;

    public event Action<TextPopUp> OnAnimationFinished;

    private void Awake()
    {
        _baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        if (_animateRoutine != null)
        {
            StopCoroutine(_animateRoutine);
            _animateRoutine = null;
        }
    }

    public void Setup(PopUpType type, string text, Vector2 position)
    {
        if (_animateRoutine != null)
            StopCoroutine(_animateRoutine);

        transform.position = position;
        transform.localScale = _baseScale;

        _textMeshProGUI.color = type switch
        {
            PopUpType.Damage => Color.red,
            PopUpType.Healing => Color.green,
            PopUpType.Pickaxe => Color.yellow,
            PopUpType.Axe => new Color(0.55f, 0.27f, 0.07f, 1f),
            PopUpType.Hammer => new Color(0.36f, 0.20f, 0.09f, 1f),
            _ => Color.white,
        };

        _textMeshProGUI.text = text;
        _animateRoutine = StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        float elapsed = 0f;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.up * _riseDistance;
        Vector3 endScale = _baseScale * _scaleMultiplier;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);

            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            transform.localScale = Vector3.Lerp(_baseScale, endScale, t);

            yield return null;
        }

        transform.position = endPosition;
        transform.localScale = _baseScale;
        _animateRoutine = null;

        OnAnimationFinished?.Invoke(this);
    }
}
