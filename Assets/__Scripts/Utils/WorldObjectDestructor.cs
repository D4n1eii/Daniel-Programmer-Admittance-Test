using System.Collections;
using UnityEngine;

public class WorldObjectDestructor : MonoBehaviour
{
    [Header("Optional explicit source (ResourceHealth, Health, or any IDepletable)")]
    [SerializeField] private MonoBehaviour _depletableSource;

    [Header("Cleanup Settings")]
    [SerializeField] protected Collider2D _collider;
    [SerializeField] protected SpriteRenderer _spriteRenderer;
    [SerializeField] protected float _destroyDelay = 0.5f;
    [SerializeField] protected float _flashHoldDuration = 0.1f;
    [Header("Optional Effects")]
    [SerializeField] protected EffectCoordinator _effectCoordinator;


    protected IDepletable _depletable;
    protected bool _isCleaningUp;

    protected virtual void Awake()
    {
        _depletable = ResolveDepletable();

        if (_collider == null)
            _collider = GetComponentInChildren<Collider2D>(true);

        if (_spriteRenderer == null)
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);

        if (_effectCoordinator == null)
            _effectCoordinator = GetComponentInChildren<EffectCoordinator>(true);
    }

    protected virtual void OnEnable()
    {
        if (_depletable != null)
            _depletable.Depleted += CleanUp;
    }

    protected virtual void OnDisable()
    {
        if (_depletable != null)
            _depletable.Depleted -= CleanUp;
    }

    private IDepletable ResolveDepletable()
    {
        if (_depletableSource is IDepletable explicitDepletable)
            return explicitDepletable;

        ResourceHealth resourceHealth = GetComponentInChildren<ResourceHealth>(true);
        if (resourceHealth != null)
            return resourceHealth;

        Health mobHealth = GetComponentInChildren<Health>(true);
        if (mobHealth is IDepletable healthAsDepletable)
            return healthAsDepletable;


        return GetComponentInChildren<IDepletable>(true);
    }

    protected virtual void CleanUp()
    {
        if (_isCleaningUp) return;
        _isCleaningUp = true;

        if (_effectCoordinator != null)
        {
            _effectCoordinator.RequestNonDirectionalEffect(EffectType.Flash);
            _effectCoordinator.RequestNonDirectionalEffect(EffectType.Squash);
        }
        StartCoroutine(CleanUpCoroutine());
    }

    protected virtual IEnumerator CleanUpCoroutine()
    {
        if (_collider != null)
            _collider.enabled = false;

        if (_spriteRenderer != null && _destroyDelay > 0f)
        {
            Color color = _spriteRenderer.color;
            float startAlpha = color.a;
            float elapsedTime = 0f;

            while (elapsedTime < _destroyDelay)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / _destroyDelay);
                color.a = Mathf.Lerp(startAlpha, 0f, t);
                _spriteRenderer.color = color;
                yield return null;
            }
        }
        Debug.Log("Destroying object");
        Destroy(gameObject);
    }

}
