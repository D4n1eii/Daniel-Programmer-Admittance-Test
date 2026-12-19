using UnityEngine;

namespace PixelRPG.Gameplay.Movement.Mobs.Sheep
{
    public class GoblinMovement : CharacterMovement
    {
        public void Move(Vector2 direction)
        {
            _moveInput = direction; 
            UpdateMovingState();
        }
    }
}