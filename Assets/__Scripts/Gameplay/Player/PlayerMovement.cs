using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    #region Private Serializable Fields
    [SerializeField] private float _moveSpeed = 5f;
    #endregion

    #region Private Fields
    private Rigidbody2D _rigidBody2D;
    private Vector3 _moveInput;

    private int _lastFacingDirection = 1;

    #endregion


    #region Events
    public event Action<bool> OnMovement;
    public event Action<int> OnDirectionChanged;
    #endregion

    #region Properties
    public bool IsMoving { get; private set; }
    #endregion

    #region Messages
    private void Awake()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 movement = _moveInput.normalized;
        

        _rigidBody2D.linearVelocity = movement * _moveSpeed;

        int direction = Math.Sign(movement.x);

        if (direction != 0 && direction != _lastFacingDirection)
        {
            _lastFacingDirection = direction;
            OnDirectionChanged?.Invoke(direction);
        }

        bool isMoving = movement.sqrMagnitude > 0f;
        if (IsMoving != isMoving)
        {
            IsMoving = isMoving;
            OnMovement?.Invoke(IsMoving);
        }
    }

    #endregion

    #region Public Methods

    public void Move(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }
    #endregion



}
