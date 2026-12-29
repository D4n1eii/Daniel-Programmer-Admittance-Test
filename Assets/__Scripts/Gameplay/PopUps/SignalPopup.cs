using System;
using System.Collections;
using UnityEngine;

public class SignalPopup : PopUp
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Animator _animator;


    private Coroutine _animateRoutine;

    public event Action<SignalPopup> AnimationFinished;

    private Transform _followTarget;
    private Vector3 _offset;

    private bool _targetAlive = true;


    private void OnDisable()
    {
        if (_animateRoutine != null)
        {
            StopCoroutine(_animateRoutine);
            _animateRoutine = null;
        }
    }

    public void SetUp(Transform followTarget = null, Vector3 offset = default)
    {
        _targetAlive = true;

        if (_animateRoutine != null)
        {
            StopCoroutine(_animateRoutine);
            _animateRoutine = null;
        }

        _followTarget = followTarget;
        _offset = offset;

        if (_followTarget != null)
            transform.position = _followTarget.position + _offset;

        _animateRoutine = StartCoroutine(Animate());
    }

    private void LateUpdate()
    {
        if (_followTarget == null) return;

        if (!_followTarget.gameObject.activeInHierarchy)
        {
            _followTarget = null;
            _targetAlive = false;

            FinishAnimation();
            return;
        }

        transform.position = _followTarget.position + _offset;
    }


    public IEnumerator Animate()
    {
        _animator.Play("Activate", 0, 0f);
        yield return null;

        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
        float duration = state.length / Mathf.Max(0.01f, state.speed * state.speedMultiplier);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        FinishAnimation();
    }

    private void FinishAnimation()
    {
        if (_animateRoutine == null) return;

        StopCoroutine(_animateRoutine);
        _animateRoutine = null;

        AnimationFinished?.Invoke(this);
    }
}
