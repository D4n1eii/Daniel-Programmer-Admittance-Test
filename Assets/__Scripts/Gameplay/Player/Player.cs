using NerdMonkeysPrototype.Enums;
using NerdMonkeysPrototype.Saves;
using UnityEngine;

namespace NerdMonkeysPrototype.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerAnimationController))]
    public class Player : MonoBehaviour
    {

        #region Private Serializable Fields
        [SerializeField]
        private RuntimeAnimatorController _warriorController;
        [SerializeField]
        private RuntimeAnimatorController _lancerController;


        #endregion


        #region Private Fields
        private PlayerAnimationController _animationController;
        #endregion
        #region Properties
        public CharacterType CharacterType { get; private set; }
        #endregion




        #region Initializers
        public void Initialize(CharacterType characterType)
        {
            CharacterType = characterType;

            RuntimeAnimatorController controller = GetAnimatorController(CharacterType);

            if (controller == null)
            {
                Debug.LogError($"No Animator Controller configured for {CharacterType}");
                return;
            }

            _animationController.SetController(controller);
        }
        #endregion


        #region Private Methods
        private RuntimeAnimatorController GetAnimatorController(CharacterType characterType)
        {
            switch (characterType)
            {
                case (CharacterType.Warrior):
                    return _warriorController;

                case (CharacterType.Lancer):
                    return _lancerController;
            }
            return null;
        }
        #endregion

        #region Messages
        private void Awake()
        {
            _animationController = GetComponent<PlayerAnimationController>();
        }
        #endregion
    }
}