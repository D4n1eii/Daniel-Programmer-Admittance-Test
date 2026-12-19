using PixelRPG.Gameplay.Mobs;
using PixelRPG.UI.Mobs.Healthbar;
using System;
using UnityEngine;

public class AgroRangeSpawner : MonoBehaviour
{
    #region Properties
    [SerializeField] private float _agroRadius = 5f;
    public RangeContainer SpawnedRange { get; private set; }
    #endregion


    #region Messages
    private void Awake()
    {
        if(SpawnedRange != null) return;

        GameObject rangeObj = new GameObject("AgroRange");
        rangeObj.transform.SetParent(transform, false);

        AgroRange agroRange = rangeObj.AddComponent<AgroRange>();
        agroRange.SetSize(agroRange.Size);
        SpawnedRange = agroRange;

    }
    #endregion
}
