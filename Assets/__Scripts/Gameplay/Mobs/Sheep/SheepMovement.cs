using UnityEngine;

namespace PixelRPG.Gameplay.Movement.Mobs.Sheep
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class SheepMovement : CharacterMovement
    {
        public void Move(Vector2 direction)
        {
            _moveInput = direction;
            UpdateMovingState();
        }
    }
}