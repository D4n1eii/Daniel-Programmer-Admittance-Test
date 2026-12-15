using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _max = 100f;

    public float Max => _max;
    public float Current { get; private set; }

    public event Action Changed;
    public event Action<Vector2> Damaged;

    public event Action Died;

    public bool _isDead = false;

    private void Awake()
    { 
        Current = _max;
    }

    public void TakeDamage(float amount,Vector2 direction)
    {
        if (_isDead) return;
        Current = Mathf.Max(Current - amount, 0f);
        Changed?.Invoke();
        Damaged?.Invoke(direction);
        if (Current == 0)
        {
            _isDead = true;
        }
        if (_isDead) Died?.Invoke();
    }

    public void Recover(float amount)
    {
        if (_isDead) return;
        Current = Mathf.Min(Current + amount, _max);
        Changed?.Invoke();
    }
}