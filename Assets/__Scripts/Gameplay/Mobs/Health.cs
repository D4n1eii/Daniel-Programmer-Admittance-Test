using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float _max = 100f;

    [SerializeField] private float current = 0;

    public float Max => _max;
    public float Current { get; private set; }
    public bool IsDead { get; private set; }

    public event Action HealthChanged;
    public event Action<Vector2> Damaged;
    public event Action RecoveredHealth;
    public event Action Died;

    private void Awake()
    {
        Current = _max;
    }

    public void TakeDamage(float amount)
    {
        ApplyDamage(amount, Vector2.zero);
    }

    public void TakeDamage(float amount, Vector2 direction)
    {
        ApplyDamage(amount, direction);
    }

    private void ApplyDamage(float amount, Vector2 direction)
    {
        if (IsDead) return;

        Current = Mathf.Max(Current - amount, 0f);
        HealthChanged?.Invoke();
        Damaged?.Invoke(direction);
        Debug.Log("Transform is " + transform.ToString());
    
        if (Current <= 0f)
        {
            IsDead = true;
            Died?.Invoke();
        }
    }

    public void RecoverHealth(float amount)
    {
        if (IsDead) return;

        Current = Mathf.Min(Current + amount, _max);

        HealthChanged?.Invoke();
        RecoveredHealth?.Invoke();
    }
}