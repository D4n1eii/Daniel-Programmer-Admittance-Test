public class AgroRangeSpawner : RangeSpawner
{
    public override string Name => $"{transform.root.name}AgroRange";

    protected override void Awake()
    {
        base.Awake();

        if (_rangeObject == null || SpawnedRange != null)
            return;

        DetectionRangeBox agroRange = _rangeObject.AddComponent<DetectionRangeBox>();
        agroRange.SetShape(_shape);
        agroRange.SetSize(_rangeSize);
        SetSpawnedRange(agroRange);
    }
}