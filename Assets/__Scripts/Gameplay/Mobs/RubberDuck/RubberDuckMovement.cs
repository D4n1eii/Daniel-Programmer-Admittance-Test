using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class RubberDuckMovement : CharacterMovement
{
    public void Move(Vector2 direction)
    {
        _moveInput = direction;
        Debug.Log(direction.ToString());
        UpdateMovingState();
    }
}
