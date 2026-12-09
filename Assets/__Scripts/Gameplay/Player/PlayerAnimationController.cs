using UnityEngine;


namespace NerdMonkeysPrototype.Gameplay.Player
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAnimationController : MonoBehaviour
    {
        #region Private Fields
        private Animator _animator;
        private PlayerMovement _movement;
        private SpriteRenderer _spriteRenderer;
        #endregion

        
        #region Messages
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _movement = GetComponent<PlayerMovement>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            _movement.OnMovement += SetMoving;
            _movement.OnDirectionChanged += FlipSprite;
        }

        private void OnDisable()
        {
            _movement.OnMovement -= SetMoving;
            _movement.OnDirectionChanged -= FlipSprite;
        }



        #endregion

        #region Public Methods
        public void SetController(RuntimeAnimatorController controller)
        {
            _animator.runtimeAnimatorController = controller;
        }


        public void SetMoving(bool isMoving)
        {
            _animator.SetBool("isMoving", isMoving);
        }

        public void FlipSprite(int direction)
        {
            _spriteRenderer.flipX = direction < 0;
        }

        #endregion



    }
}