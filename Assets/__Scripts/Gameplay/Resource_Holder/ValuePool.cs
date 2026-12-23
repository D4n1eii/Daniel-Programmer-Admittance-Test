using System;
using UnityEngine;

public sealed class ValuePool
{
    public float Max { get; private set; }
    public float Current { get; private set; }
    public bool IsEmpty => Current <= 0f;

    public event Action Changed;
    public event Action Depleted;

    public ValuePool(float max)
    {
        Max = Mathf.Max(0f, max);
        Current = Max;
    }

    public void Reduce(float amount)
    {
        if (IsEmpty || amount <= 0f) return;

        Current = Mathf.Max(Current - amount, 0f);
        Changed?.Invoke();

        if (IsEmpty)
            Depleted?.Invoke();
    }

    public void Restore(float amount)
    {
        if (IsEmpty || amount <= 0f) return;

        Current = Mathf.Min(Current + amount, Max);
        Changed?.Invoke();
    }
}
