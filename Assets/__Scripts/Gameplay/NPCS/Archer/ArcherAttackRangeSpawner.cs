using UnityEngine;

public class ArcherAttackRangeSpawner : RangeSpawner
{
    [SerializeField] private float _attackRange = 0.5f;
    public override string Name => name + "AttackRange";
    protected override void Awake()
    {
        base.Awake();
        if (_rangeObject == null || SpawnedRange != null)
            return;

        ArcherAttackRange toolRange = _rangeObject.AddComponent<ArcherAttackRange>();
        toolRange.name = Name;
        toolRange.SetSize(_attackRange);
        toolRange.SetShape(_shape);
        SetSpawnedRange(toolRange);
    }
}
