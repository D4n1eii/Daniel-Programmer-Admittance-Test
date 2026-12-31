using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Animator _animator;

    [SerializeField] private float arcHeight = 2;

    [SerializeField] private float duration = 0.5f;

    public event Action<Projectile> AnimationFinished;

    private Transform _followTarget;
    public Transform FollowTarget => _followTarget;

    public Vector2 _cachedTargetPosition;

    public Vector2 _cachedProjectilePosition;

    private Coroutine _animateRoutine;

    [SerializeField] private ProjectileSpriteCatalog _projectileCatalog;
    public void SetUp(Transform followTarget,ProjectileType type)
    {
        if (_animateRoutine != null)
            StopCoroutine(_animateRoutine);

        _followTarget = followTarget;
        _spriteRenderer.sprite = _projectileCatalog.GetSprite(type);
        _cachedTargetPosition = followTarget.position;
        _cachedProjectilePosition = transform.position;
        _animateRoutine = StartCoroutine(Animate());
    }

    private void OnDisable()
    {
        if (_animateRoutine != null)
        {
            StopCoroutine(_animateRoutine);
            _animateRoutine = null;
        }
    }

    private IEnumerator Animate()
    {
        float elapsed = 0f;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = _cachedTargetPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float distance = (endPosition - startPosition).magnitude;
            float nextX = Mathf.Lerp(startPosition.x, endPosition.x,Mathf.Clamp01(elapsed/duration));
            float baseY = Mathf.Lerp(startPosition.y, endPosition.y, (nextX - startPosition.x) / distance);
            float arc = arcHeight * (nextX - startPosition.x) * (nextX - endPosition.x) / (-0.25f * distance * distance);
            Vector3 nextPos = new Vector3(nextX, baseY + arc, transform.position.z);
            transform.SetPositionAndRotation(nextPos, LookAt2D(nextPos - transform.position));
            yield return null;
        }
        transform.position = endPosition;
        _animateRoutine = null;
        AnimationFinished?.Invoke(this);
    }
    static Quaternion LookAt2D(Vector2 forward)
    {
        return Quaternion.Euler(0, 0, Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg);
    }
}
