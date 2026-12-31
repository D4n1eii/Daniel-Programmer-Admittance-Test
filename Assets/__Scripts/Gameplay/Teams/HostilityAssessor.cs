using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;


public enum Relation
{
    Hostile,
    Friendly,
    Neutral,
}


[Serializable]
public struct FactionRelation
{
    public Faction faction1;
    public Faction faction2;

    public Relation relation;

}
public class HostilityAssessor : MonoBehaviour
{

    public static HostilityAssessor Instance { get; private set; }
    private Dictionary<Tuple<Faction, Faction>, Relation> _factionRelationships = new();

    [SerializeField] private List<FactionRelation> _defaultRelations;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (FactionRelation fr in _defaultRelations)
        {
            Tuple<Faction,Faction> tpl = new Tuple<Faction,Faction>(fr.faction1, fr.faction2);

            _factionRelationships[tpl] = fr.relation;
        }
    }

    public bool TestHostile(Faction f1, Faction f2)
    {
        var tpl = new Tuple<Faction, Faction>(f1, f2);
        return _factionRelationships.TryGetValue(tpl, out Relation rel) && rel == Relation.Hostile;
    }
}
