using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PixelRPG.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Private Serializable Fields
        [SerializeField] private float _movementSpeed = 5f;
        #endregion

        #region Private Fields
        private Rigidbody2D _rigidBody2D;
        private Vector2 _moveInput;

        private bool _isMoving = false;
        private float _lastDirection = 0f;

        #endregion

        #region Events
        public static event Action<bool> MovementChanged;
        public static event Action<float> DirectionChanged;

        #endregion

        #region Messages
        private void Awake()
        {
            _rigidBody2D = GetComponent<Rigidbody2D>();
        }
        private void FixedUpdate()
        {
            _rigidBody2D.linearVelocity = _moveInput * _movementSpeed;
        }
        #endregion

        #region Private Methods
        private void UpdateMovingState()
        {
            bool movingNow = _moveInput.sqrMagnitude > 0.001f;
            if (movingNow != _isMoving)
            {
                _isMoving = movingNow;
                MovementChanged?.Invoke(_isMoving);
            }

            float horizontalNow = Mathf.Abs(_moveInput.x) > 0.001f ? Mathf.Sign(_moveInput.x) : 0f;
            if (Mathf.Abs(horizontalNow - _lastDirection) > 0.001f)
            {
                _lastDirection = horizontalNow;
                DirectionChanged?.Invoke(_lastDirection);
            }
        }
        #endregion

        #region Public Methods
        public void Move(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
            UpdateMovingState();
        }
        #endregion
    }
}