using System;
using UnityEngine;

public class GoldRock : MonoBehaviour, IMineable
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponentInChildren<Health>();
    }

    public void Mine(float damage)
    {
        _health.TakeDamage(damage);
    }
}