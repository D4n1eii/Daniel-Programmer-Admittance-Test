using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

namespace PixelRPG.Animation.Player { 
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]

    public class PlayerAnimationController : MoveableAnimationController
    {
        #region Private Fields
        private PlayerToolAction _playerToolAction;
        #endregion
        #region Messages

        protected override void Awake()
        {
            base.Awake();
            _playerToolAction = GetComponent<PlayerToolAction>();
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            PlayerToolSelector.OnToolEquip += HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip += HandleToolUnEquip;
            _playerToolAction.OnToolUsed += PlayToolAnimation;
            _playerToolAction.OnKnifeUsed += PlayToolAnimation;

        }
            
        protected override void OnDisable()
        {
            base.OnDisable();
            PlayerToolSelector.OnToolEquip -= HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip -= HandleToolUnEquip;
            _playerToolAction.OnToolUsed -= PlayToolAnimation;
        }
        #endregion

        #region Private Methods
        private void PlayToolAnimation()
        {
            if (_animator.GetFloat(AnimatorHashes.Player.Tool) != 0)
            {
                _animator.SetTrigger(AnimatorHashes.Player.Interact);
            }
        }
        #endregion

        #region Event Methods

       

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
