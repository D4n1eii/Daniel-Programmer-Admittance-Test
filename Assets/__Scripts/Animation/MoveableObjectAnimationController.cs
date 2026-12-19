using PixelRPG.Gameplay.Movement;
using UnityEngine;

namespace PixelRPG.Animation
{
    public class MoveableObjectAnimationController : ObjectAnimationController
    {

        #region Protected Fields

        protected CharacterMovement _characterMovement;

        protected override void Awake()
        {
            base.Awake();
            if (_characterMovement == null)
                _characterMovement = GetComponent<CharacterMovement>();

            _characterMovement = GetComponentInParent<CharacterMovement>();

        }

        protected virtual void OnEnable()
        {
            if (_characterMovement != null)
                _characterMovement.MovementChanged += HandleMovementChanged;
        }

        protected virtual void OnDisable()
        {
            if (_characterMovement != null)
                _characterMovement.MovementChanged -= HandleMovementChanged;
        }

        protected virtual void HandleMovementChanged(bool isMoving)
        {
            if (_animator != null)
                _animator.SetBool(AnimatorHashes.Player.IsMoving, isMoving);
        }
        #endregion
    }
}
