using PixelRPG.Animation.Player;
using PixelRPG.Gameplay.Movement.Player;
using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelRPG.Gameplay.Player
{
    public class Player : MonoBehaviour
    {
        private void Awake()
        {
            ItemCollector collector = GetComponentInChildren<ItemCollector>();
            PlayerInventory inventory = collector.PlayerInventory;
            inventory.ClearInventory();
        }
    }
}