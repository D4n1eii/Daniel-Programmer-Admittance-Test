using UnityEngine;

public class PlayerToolRangeSpawner : MonoBehaviour
{
    [SerializeField] private float _toolSize = 0.5f;
    public PlayerToolRange SpawnedRange { get; private set; }

    private void Awake()
    {
        GameObject rangeObj = new GameObject("PlayerToolRange");
        rangeObj.transform.SetParent(transform, false);

        SpawnedRange = rangeObj.AddComponent<PlayerToolRange>();
        SpawnedRange.SetSize(_toolSize);
    }
}