using PixelRPG.Gameplay.Mobs;
using System;
using UnityEngine;

public abstract class RangeSpawner : MonoBehaviour
{
    public RangeContainer SpawnedRange { get; protected set; }
    public event Action<RangeContainer> RangeSpawned;

    [SerializeField] protected Shape _shape = Shape.Circle;

    [SerializeField] protected float _rangeSize = 1f;

    protected GameObject _rangeObject;

    public abstract string Name { get; }

    protected virtual void Awake()
    {
        if (SpawnedRange != null)
            return;

        _rangeObject = new GameObject(Name);
        _rangeObject.transform.SetParent(transform, false);
    }

    protected void SetSpawnedRange(RangeContainer range)
    {
        SpawnedRange = range;
        RangeSpawned?.Invoke(SpawnedRange);
    }
}