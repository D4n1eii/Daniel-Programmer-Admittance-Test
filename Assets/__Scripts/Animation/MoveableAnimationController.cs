using PixelRPG.Gameplay.Movement;
using UnityEngine;

namespace PixelRPG.Animation
{
    public class MoveableAnimationController : MonoBehaviour
    {

        #region Protected Fields
        protected CharacterMovement _characterMovement;
        protected Animator _animator;
        protected SpriteRenderer _spriteRenderer;
        #endregion
        #region Messages
        protected virtual void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _animator = GetComponentInChildren<Animator>();
            _characterMovement = GetComponent<CharacterMovement>();
        }

        #region Messages


        protected virtual void OnEnable()
        {
            _characterMovement.MovementChanged += HandleMovementChanged;
            _characterMovement.DirectionChanged += HandleSpriteFlip;
 

        }

        protected virtual void OnDisable()
        {
            _characterMovement.MovementChanged -= HandleMovementChanged;
            _characterMovement.DirectionChanged -= HandleSpriteFlip;
    
        }
        #endregion

        protected void HandleSpriteFlip(float direction)
        {
            if (direction != 0)
            {
                _spriteRenderer.flipX = direction < 0;
            }
        }

        protected void HandleMovementChanged(bool isMoving)
        {
            _animator.SetBool(AnimatorHashes.Player.IsMoving, isMoving);
        }

        #endregion
    }
}
