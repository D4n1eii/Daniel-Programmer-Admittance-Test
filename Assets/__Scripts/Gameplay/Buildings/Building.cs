using UnityEngine;

public class Building : MonoBehaviour, IHammerable
{
    [SerializeField] private Health _health;


    public void Hammer(float strength)
    {
        _health.RecoverHealth(strength);
    }
}
