using System;
using UnityEngine;

public class GoldRock : MonoBehaviour, IMineable
{
    [SerializeField] private ResourceHealth _goldResourceHealth;

    public event Action Depleted;


    public void Mine(float damage)
    {
        if (_goldResourceHealth == null) return;
        _goldResourceHealth.ApplyWear(damage);
    }


}