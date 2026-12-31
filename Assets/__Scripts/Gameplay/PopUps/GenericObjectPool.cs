using UnityEngine;
using UnityEngine.Pool;

public abstract class GenericObjectPool<TPoolable, TPayload> : MonoBehaviour
    where TPoolable : Component
    where TPayload : IPayload
{
    protected ObjectPool<TPoolable> _pool;

    [SerializeField] protected TPoolable _poolablePrefab;

    protected int _index = 0;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<TPoolable>(
            createFunc: CreatePoolable,
            actionOnGet: OnPoolableGet,
            actionOnRelease: OnPoolableRelease,
            actionOnDestroy: OnPoolableDestroy
        );
        DontDestroyOnLoad(gameObject);
    }

    protected abstract void OnEnable();

    protected abstract void OnDisable();

    protected virtual void OnDestroy()
    {
        _pool?.Dispose();
    }

    protected virtual void HandlePoolRequest(TPayload payload)
    {
        if (_pool == null) return;

        TPoolable poolable = _pool.Get();
        poolable.transform.position = payload.Position;
        ConfigurePoolable(poolable, payload);
    }

    protected abstract void ConfigurePoolable(TPoolable popUp, TPayload payload);

    protected virtual TPoolable CreatePoolable()
    {
        TPoolable poolable = Instantiate(_poolablePrefab, transform.position, Quaternion.identity, transform);
        poolable.gameObject.SetActive(false);
        return poolable;
    }

    protected virtual void OnPoolableGet(TPoolable poolable)
    {
        poolable.gameObject.SetActive(true);
    }

    protected virtual void OnPoolableRelease(TPoolable poolable)
    {
        if (poolable == null) return;
        poolable.gameObject.SetActive(false);
    }

    protected virtual void OnPoolableDestroy(TPoolable poolable)
    {
        if (poolable == null) return;
        Destroy(poolable.gameObject);
    }
}
