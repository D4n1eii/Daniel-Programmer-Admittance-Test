using System.Collections;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class MobDeath : MonoBehaviour
{
    [SerializeField] private float _destroyDelay = 1f;

    private Health _health;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        _health.Died += CleanUpMob;
    }

    private void OnDisable()
    {
        _health.Died -= CleanUpMob;
    }

    private void CleanUpMob()
    {
        StartCoroutine(CleanUpCoroutine());
    }

    public IEnumerator CleanUpCoroutine()
    {
        Color color = _spriteRenderer.color;
        float startAlpha = color.a;
        float elapsedTime = 0f;

        while (elapsedTime < _destroyDelay)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsedTime / _destroyDelay);
            _spriteRenderer.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
