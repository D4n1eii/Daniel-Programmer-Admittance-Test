using PixelRPG.Gameplay.Player.Tool;
using UnityEngine;

namespace PixelRPG.Animation.Player { 
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]

    public class PlayerAnimationController : MoveableObjectAnimationController
    {
        #region Private Fields
        private PlayerToolAction _playerToolAction;
        private PlayerAttack _playerAttack;

        [SerializeField] private PlayerInventory _playerInventory;

        #endregion
        #region Messages

        protected override void Awake()
        {
            base.Awake();
            _playerToolAction = transform.parent.gameObject.GetComponentInChildren<PlayerToolAction>();
            _playerAttack = transform.parent.gameObject.GetComponentInChildren<PlayerAttack>();
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            PlayerToolSelector.OnToolEquip += HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip += HandleToolUnEquip;
            _playerToolAction.ToolUseStarted += PlayToolAnimation;
            _playerAttack.AttackStarted += PlayAttackAnimation;
            _playerInventory.SelectedItemChanged += HoldItem;


        }
            
        protected override void OnDisable()
        {
            base.OnDisable();
            PlayerToolSelector.OnToolEquip -= HandleToolEquip;
            PlayerToolSelector.OnToolUnEquip -= HandleToolUnEquip;
            _playerToolAction.ToolUseStarted -= PlayToolAnimation;
            _playerAttack.AttackStarted -= PlayAttackAnimation;
            _playerInventory.SelectedItemChanged -= HoldItem;
        }
        #endregion

        #region Private Methods


        public void HoldItem(Item item)
        {
            HeldItemId id = item != null ? item._heldItemId : HeldItemId.None;
            _animator.SetFloat(AnimatorHashes.Player.HeldItem, (float)id);
        }
        #endregion

        #region Event Methods



        private void PlayToolAnimation()
        {
       
            _animator.SetTrigger(AnimatorHashes.Player.Interact);
        }

        private void PlayAttackAnimation()
        {
            _animator.SetTrigger(AnimatorHashes.Player.Interact);
        }

        private void HandleToolEquip(int tool)
        {
            _animator.SetFloat(AnimatorHashes.Player.Tool, (float)tool);
        }

        private void HandleToolUnEquip()
        {
            _animator.SetFloat(AnimatorHashes.Player.Tool, 5f);
        }
        
        #endregion
    }
}
