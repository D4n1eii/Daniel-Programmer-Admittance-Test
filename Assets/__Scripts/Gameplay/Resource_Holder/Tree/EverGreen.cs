using System;
using UnityEngine;

public class EverGreen : MonoBehaviour , IChoppable
{
    [SerializeField] private ResourceHealth _everGreenResourceHealth;

    public event Action Depleted;

    public void Chop(float damage)
    {
        if (_everGreenResourceHealth == null) return;
        _everGreenResourceHealth.ApplyWear(damage);
    }

}
