using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PixelRPG.Gameplay.Movement.Player { 
 
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : CharacterMovement
    {
        #region Public Methods
        public void Move(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
            UpdateMovingState();
        }
        #endregion
    }
}