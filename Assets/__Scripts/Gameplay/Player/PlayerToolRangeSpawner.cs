using UnityEngine;

public class PlayerToolRangeSpawner : RangeSpawner
{
    [SerializeField] private float _toolSize = 0.5f;

    public override string Name => "PlayerToolRange";

    protected override void Awake()
    {
        base.Awake();
        PlayerToolRange toolRange = _rangeObject.AddComponent<PlayerToolRange>();
        toolRange.SetSize(_toolSize);
        SpawnedRange = toolRange;
    }

}