using UnityEngine;

public class GoblinRangeSpawner : RangeSpawner
{
    [SerializeField] private float _toolSize = 0.5f;

    protected override void Awake()
    {
        base.Awake();
        if (_rangeObject == null || SpawnedRange != null)
            return;

        GoblinAttackRange toolRange = _rangeObject.AddComponent<GoblinAttackRange>();
        toolRange.SetSize(_toolSize);
        SetSpawnedRange(toolRange);
    }
}