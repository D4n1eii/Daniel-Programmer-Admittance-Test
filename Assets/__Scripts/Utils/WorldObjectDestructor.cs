using PixelRPG.Gameplay.Movement;
using System.Collections;
using UnityEngine;

public class WorldObjectDestructor : MonoBehaviour
{
    [SerializeField] protected float _destroyDelay = 1f;

    protected Health _health;
    protected SpriteRenderer _spriteRenderer;

    protected Animator _animator;

    private Collider2D _collider;




    protected virtual void Awake()
    {
        _health = GetComponentInChildren<Health>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _animator = GetComponentInChildren<Animator>();
    }

    protected void OnEnable()
    {
        _health.Died += CleanUp;
    }

    protected void OnDisable()
    {
        _health.Died -= CleanUp;
    }

    protected virtual void CleanUp()
    {
        StartCoroutine(CleanUpCoroutine());
    }

    protected IEnumerator CleanUpCoroutine()
    {
        _collider = GetComponent<Collider2D>();

        _collider.enabled = false;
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
