using UnityEngine;

public class GoblinAttackRangeSpawner : RangeSpawner
{
    [SerializeField] private float _attackRange = 0.5f;
    public override string Name => name + "AttackRange";
    protected override void Awake()
    {
        base.Awake();
        if (_rangeObject == null || SpawnedRange != null)
            return;

        GoblinAttackRange toolRange = _rangeObject.AddComponent<GoblinAttackRange>();
        toolRange.name = Name;
        toolRange.SetSize(_attackRange);
        toolRange.SetShape(_shape);
        SetSpawnedRange(toolRange);
    }
}