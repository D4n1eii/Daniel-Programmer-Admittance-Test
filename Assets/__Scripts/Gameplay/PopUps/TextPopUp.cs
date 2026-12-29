using NerdMonkeysPrototype.Generated;
using System;
using System.Collections;
using TMPro;
using UnityEngine;



public class TextPopUp : PopUp
{
    [SerializeField] private TextMeshProUGUI _textMeshProGUI;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _scaleMultiplier = 2f;


    public event Action<TextPopUp> AnimationFinished;
    private Vector3 _baseScale;

    private Coroutine _animateRoutine;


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

    public void SetUp(float number,TextType type)
    {
        if (_animateRoutine != null)
            StopCoroutine(_animateRoutine);

        transform.localScale = _baseScale;

        _textMeshProGUI.color = type switch
        {
            TextType.Damage => Color.red,
            TextType.Gold => Color.yellow,
            TextType.Rock => Color.blue,
            TextType.Axe => Color.brown,
            TextType.Hammer => Color.sandyBrown,
            TextType.Healing => Color.green,
            _ => Color.white,
        };
        Canvas canvas = _textMeshProGUI.GetComponentInParent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingLayerName = LayerNames.PopUps;
        canvas.sortingOrder = 10;
        _textMeshProGUI.text = number.ToString();
        _animateRoutine = StartCoroutine(Animate());
    }

    private  IEnumerator Animate()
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

        AnimationFinished?.Invoke(this);
    }

    
}
