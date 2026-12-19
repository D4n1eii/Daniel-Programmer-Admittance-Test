using UnityEngine;

public class Tree : MonoBehaviour , IChoppable
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponentInChildren<Health>();
    }

    public void Chop(float damage)
    {
        _health.TakeDamage(damage);
    }
}
