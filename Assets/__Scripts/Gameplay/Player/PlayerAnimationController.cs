using UnityEngine;
using PixelRPG.Animation;

namespace PixelRPG.Gameplay.Player { 
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimationController : MonoBehaviour
    {
        #region Private Fields
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        #endregion

        #region Messages
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            PlayerMovement.MovementChanged += HandleMovementChanged;
            PlayerMovement.DirectionChanged += HandleSpriteFlip;
            PlayerToolSelector.OnToolEquip += HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip += HandleToolUnEquip;

        }

        private void OnDisable()
        {
            PlayerMovement.MovementChanged -= HandleMovementChanged;
            PlayerMovement.DirectionChanged -= HandleSpriteFlip;
            PlayerToolSelector.OnToolEquip -= HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip -= HandleToolUnEquip;
        }
        #endregion

        #region Public Methods
        public void InteractTool()
        {
            if (_animator.GetFloat(AnimatorHashes.Player.Tool) != 0)
            {
                _animator.SetTrigger(AnimatorHashes.Player.Interact);
            }
        }
        #endregion

        #region Event Methods

        private void HandleSpriteFlip(float direction)
        {
            if (direction != 0)
            {
                _spriteRenderer.flipX = direction < 0;
            }
        }
        private void HandleMovementChanged(bool isMoving)
        {
            _animator.SetBool(AnimatorHashes.Player.IsMoving, isMoving);
        }

        private void HandleToolEquip(int tool)
        {
            _animator.SetFloat(AnimatorHashes.Player.Tool, (float)tool);
        }

        private void HandleToolUnEquip()
        {
            _animator.SetFloat(AnimatorHashes.Player.Tool, 0f);
        }

        
        #endregion
    }
}
