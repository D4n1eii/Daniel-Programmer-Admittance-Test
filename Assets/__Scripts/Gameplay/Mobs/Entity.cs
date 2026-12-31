using UnityEngine;

public enum Faction
{
    Good,
    Bad
}
public abstract class Entity : MonoBehaviour, IFactionProvider
{
    [SerializeField] private Faction _faction;
    public Faction Faction => _faction;
}
