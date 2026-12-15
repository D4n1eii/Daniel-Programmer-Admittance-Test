using UnityEngine;

public class PlayerToolRangeSpawner : MonoBehaviour
{
    [SerializeField] private float _toolRadius = 1f;
    public PlayerToolRange SpawnedRange { get; private set; }

    private void Awake()
    {
        GameObject rangeObj = new GameObject("ToolRange");
        rangeObj.transform.SetParent(transform, false);

        SpawnedRange = rangeObj.AddComponent<PlayerToolRange>();
        SpawnedRange.SetSize(_toolRadius);
    }
}