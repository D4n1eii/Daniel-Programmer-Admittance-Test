using System;
using UnityEngine;

public class ResourceHealth : MonoBehaviour , IDepletable
{
    [SerializeField] private float _max = 100f;

    private ValuePool _valuePool;

    public float Max => _valuePool != null ? _valuePool.Max : _max;
    public float Current => _valuePool != null ? _valuePool.Current : _max;
    public bool IsDepleted => _valuePool != null && _valuePool.IsEmpty;

    public event Action Changed;
    public event Action Restored;
    public event Action Depleted;
    public event Action Damaged;

    private void Awake()
    {
        _valuePool = new ValuePool(_max);
        _valuePool.Changed += HandleChanged;
        _valuePool.Depleted += HandlePoolDepleted;
    }

    private void OnDestroy()
    {
        if (_valuePool == null) return;
        _valuePool.Changed -= HandleChanged;
        _valuePool.Depleted -= HandlePoolDepleted;
    }

    public void ApplyWear(float amount)
    {
        if (_valuePool == null || IsDepleted || amount <= 0f) return;

        _valuePool.Reduce(amount);
        Damaged?.Invoke();
    }


    public void Restore(float amount)
    {
        if (_valuePool == null || amount <= 0f) return;
        _valuePool.Restore(amount);
        Restored?.Invoke();
    }

    private void HandleChanged() => Changed?.Invoke();
    private void HandlePoolDepleted()
    {
        Depleted?.Invoke();
    }

}
