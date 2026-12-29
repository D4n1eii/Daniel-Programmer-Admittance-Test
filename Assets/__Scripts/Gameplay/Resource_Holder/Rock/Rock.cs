using System;
using UnityEngine;

public class Rock : MonoBehaviour, IMineable
{
    [SerializeField] protected ResourceHealth _rockResourceHealth;

    public event Action Depleted;


    public virtual void Mine(float damage)
    {
        if (_rockResourceHealth == null)
        {
            Debug.Log("Is null");
            return;
        }
        _rockResourceHealth.ApplyWear(damage);
        Debug.Log(_rockResourceHealth.Current);
    }
}
