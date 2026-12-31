using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignalPopup : PopUp
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Animator _animator;

    public event Action<SignalPopup> AnimationFinished;

    private Health _targetHealth;

    private bool _targetAlive;
    private Transform _followTarget;
    public Transform FollowTarget => _followTarget;
    private Vector3 _offset;

    private bool _isPlaying;

    private readonly HashSet<Transform> _activeTargets = new();

    public void SetUp(Transform followTarget = null, Vector3 offset = default)
    {
        UnsubscribeHealth();

        _followTarget = followTarget;
        _offset = offset;
        _targetAlive = false;

        if (_followTarget != null)
        {
            _targetHealth = _followTarget.root.GetComponentInChildren<Health>();
            if (_targetHealth != null) _targetHealth.Died += NotifyTargetDied;

            _targetAlive = true;
            transform.position = _followTarget.position + _offset;
        }

        if (!_isPlaying)
            PlayActivate();
    }

    private void UnsubscribeHealth()
    {
        if (_targetHealth != null)
        {
            _targetHealth.Died -= NotifyTargetDied;
            _targetHealth = null;
        }
    }

    public void NotifyTargetDied()
    {
        _targetAlive = false;
        Debug.Log("Notified died");
    }
    public void PlayActivate()
    {
        _isPlaying = true;
        _animator.Play("Activate");
        StartCoroutine(WaitForActivate());
    }


    private IEnumerator WaitForActivate()
    {
        yield return null;

        while (true)
        {
            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (!stateInfo.IsName("Activate") || stateInfo.normalizedTime >= 1f || _targetAlive == false)
            {
                break;
            }
            yield return null;
        }
        _isPlaying = false;
        UnsubscribeHealth();
        AnimationFinished?.Invoke(this);
    }
    private void LateUpdate()
    {
        if (_followTarget == null) return;

        if (!_followTarget.gameObject.activeInHierarchy)
        {
            _followTarget = null;
            return;
        }

        transform.position = _followTarget.position + _offset;
    }    
}
