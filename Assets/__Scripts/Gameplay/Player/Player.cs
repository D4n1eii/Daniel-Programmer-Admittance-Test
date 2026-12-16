using PixelRPG.Animation.Player;
using PixelRPG.Gameplay.Movement.Player;
using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelRPG.Gameplay.Player
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerAnimationController))]
    [RequireComponent(typeof(PlayerToolSelector))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlayerToolAction))]




    public class Player : MonoBehaviour
    {
        private void Awake()
        {
            ItemCollector collector = GetComponent<ItemCollector>();
            PlayerInventory inventory = collector.PlayerInventory;
            inventory.ClearInventory();
        }
    }
}