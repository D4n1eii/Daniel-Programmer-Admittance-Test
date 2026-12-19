using PixelRPG.Gameplay.Player;
using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

public abstract class PlayerToolBehaviour : MonoBehaviour
{
    public abstract ToolType ToolType { get; }

    public abstract void Use();

    protected PlayerToolRange _toolRange;

    protected void Initialize()
    {
        Player player = GetComponentInParent<Player>();


        PlayerToolRangeSpawner spawner =
            player.GetComponentInChildren<PlayerToolRangeSpawner>(true);

   

        _toolRange = spawner.SpawnedRange;
    }
}