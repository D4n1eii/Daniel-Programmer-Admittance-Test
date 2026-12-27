using PixelRPG.Gameplay.Movement;
using UnityEngine;
public class SpriteFlipper : MonoBehaviour
{


    [SerializeField] private CharacterMovement _characterMovement;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private void OnEnable()
    {
        if (_characterMovement != null)
            _characterMovement.DirectionChanged += HandleDirectionChanged;
    }

    private void OnDisable()
    {
        if (_characterMovement != null)
            _characterMovement.DirectionChanged -= HandleDirectionChanged;
    }

    private void HandleDirectionChanged(float direction)
    {
        FaceDirection(direction);
    }

    public void FaceDirection(float direction)
    {
        if (_spriteRenderer == null || Mathf.Approximately(direction, 0f))
            return;

        _spriteRenderer.flipX = direction < 0f;
    }
}
