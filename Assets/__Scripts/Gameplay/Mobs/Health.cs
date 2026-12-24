using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable , IDepletable
{
    [SerializeField] private float _max = 100f;

    private ValuePool _valuePool;

    public float Max => _valuePool != null ? _valuePool.Max : _max;
    public float Current => _valuePool != null ? _valuePool.Current : _max;
    public bool IsDead => _valuePool.IsEmpty;

    public event Action HealthChanged;
    public event Action<Vector2> Damaged;
    public event Action RecoveredHealth;
    public event Action Died;
    public event Action Depleted;

    private void Awake()
    {
        _valuePool = new ValuePool(_max);
        _valuePool.Changed += HandlePoolChanged;
        _valuePool.Depleted += HandlePoolDepleted;
    }

    private void OnDestroy()
    {
        if (_valuePool == null) return;
        _valuePool.Changed -= HandlePoolChanged;
        _valuePool.Depleted -= HandlePoolDepleted;
    }

    public void TakeDamage(float amount)
    {
        TakeDamage(amount, Vector2.zero);

    }

    public void TakeDamage(float amount, Vector2 direction)
    {
        if (_valuePool == null || IsDead || amount <= 0f) return;

        float before = Current;
        _valuePool.Reduce(amount);

        float after = Current;
        Damaged?.Invoke(direction);
    }


    public void RecoverHealth(float amount)
    {
        if (_valuePool == null || IsDead || amount <= 0f) return;

        _valuePool.Restore(amount);
        RecoveredHealth?.Invoke();
    }

    private void HandlePoolChanged()
    {
        HealthChanged?.Invoke();
    }

    private void HandlePoolDepleted()
    {
        Died?.Invoke();
        Depleted?.Invoke();
    }
}
