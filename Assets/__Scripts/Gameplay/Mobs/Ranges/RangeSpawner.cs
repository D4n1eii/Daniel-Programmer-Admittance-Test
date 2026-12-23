using PixelRPG.Gameplay.Mobs;
using System;
using Unity.VisualScripting;
using UnityEngine;

public abstract class RangeSpawner : MonoBehaviour
{
    [SerializeField] protected float _agroRadius = 5f;

    public RangeContainer SpawnedRange { get; protected set; }
    public event Action<RangeContainer> RangeSpawned;

    protected GameObject _rangeObject;

    protected virtual void Awake()
    {
        if (SpawnedRange != null)
            return;

        string rangeName = $"{transform.root.name.FirstCharacterToUpper()}Range";
        _rangeObject = new GameObject(rangeName);
        _rangeObject.transform.SetParent(transform, false);
    }

    protected void SetSpawnedRange(RangeContainer range)
    {
        SpawnedRange = range;
        RangeSpawned?.Invoke(SpawnedRange);
    }
}