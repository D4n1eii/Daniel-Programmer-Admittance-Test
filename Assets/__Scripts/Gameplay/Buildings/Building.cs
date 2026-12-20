using UnityEngine;

public class Building : MonoBehaviour, IHammerable
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponentInChildren<Health>();
    }

    public void Hammer(float strength)
    {
        _health.RecoverHealth(strength);
    }
}
