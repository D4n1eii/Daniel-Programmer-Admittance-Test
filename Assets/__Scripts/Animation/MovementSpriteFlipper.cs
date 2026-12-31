using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class MovementSpriteFlipper : SpriteFacingController
{
    [SerializeField] private CharacterMovement _characterMovement;


    protected override void OnEnable()
    {
        if (_characterMovement != null)
            _characterMovement.DirectionChanged += HandleDirectionChanged;
    }

    protected override void OnDisable()
    {
        if (_characterMovement != null)

        _characterMovement.DirectionChanged -= HandleDirectionChanged;
    }

    public void HandleDirectionChanged(float direction)
    {
        FaceDirection(direction);
    }
}
