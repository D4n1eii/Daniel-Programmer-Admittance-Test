using System;
using UnityEngine;


namespace PixelRPG.Gameplay.Movement
{
    public class CharacterMovement : MonoBehaviour
    {
        [SerializeField] protected float _movementSpeed = 5f;

        protected Rigidbody2D _rigidBody2D;
        protected Vector2 _moveInput;

        public event Action<bool> MovementChanged;
        public event Action<float> DirectionChanged;

        private float _knockbackRemaining;

        public void PauseForKnockback(float duration) => _knockbackRemaining = duration;


        protected bool _isMoving;
        protected float _lastDirection;

        protected virtual void Awake()
        {
            _rigidBody2D = GetComponent<Rigidbody2D>();
        }

        protected virtual void FixedUpdate()
        {
            if (_knockbackRemaining > 0f)
            {
                _knockbackRemaining -= Time.fixedDeltaTime;
                return; 
            }

            _rigidBody2D.linearVelocity = _moveInput * _movementSpeed;
        }

        public void SetMovement(Vector2 movement)
        {
            _moveInput = movement;
            UpdateMovingState();
        }

        public void StopMoving()
        {
            _moveInput = Vector2.zero;
            UpdateMovingState();
        }
        protected void UpdateMovingState()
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

    }
}