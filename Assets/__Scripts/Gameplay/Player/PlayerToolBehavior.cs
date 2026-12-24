using PixelRPG.Gameplay.Player;
using PixelRPG.Gameplay.Player.Tool;
using Unity.VisualScripting;
using UnityEngine;

public abstract class PlayerToolBehaviour : MonoBehaviour
{
    public abstract ToolType ToolType { get; }

    public abstract void Use(float amount);
 

    protected PlayerToolRange _toolRange;

    [SerializeField] private Player _player;

    protected void Initialize()
    {
        
        PlayerToolRangeSpawner spawner = _player.GetComponentInChildren<PlayerToolRangeSpawner>(true);

        _toolRange = (PlayerToolRange)spawner.SpawnedRange;
    }
}