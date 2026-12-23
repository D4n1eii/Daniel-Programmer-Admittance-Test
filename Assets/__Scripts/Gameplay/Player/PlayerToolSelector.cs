using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelRPG.Gameplay.Player.Tool
{

    public enum ToolType
    {
        None = 0,
        Axe = 1,
        Pickaxe = 2,
        Hammer = 3,
        Knife = 4
    }
    [RequireComponent(typeof(PlayerToolAction))]
    public class PlayerToolSelector : MonoBehaviour
    {
        #region Private Serializable Fields
        [SerializeField] private int _equippedTool;
        #endregion

        #region Private Fields
        private PlayerToolAction _toolAction;

        #endregion
        #region Events
        public static event Action<int> OnToolEquip;
        public static event Action OnToolUnEquip;
        [SerializeField] private PlayerAttack _playerAttack;
        public ToolType EquippedTool => (ToolType)_equippedTool;

        private void Awake()
        {
            _toolAction = GetComponent<PlayerToolAction>();

            if (_toolAction == null)
                Debug.LogError("PlayerToolSelector: PlayerToolAction not found!");

            if (_playerAttack == null)
                Debug.LogError("PlayerToolSelector: PlayerAttack not found!");
        }
        #endregion
        public void SelectTool(InputAction.CallbackContext context)
        {

            if (_toolAction.IsBusy || _playerAttack.IsBusy)
                return;


            if (!context.performed)
                return;



            if (_toolAction.IsBusy || _playerAttack.IsBusy)
                return;
            if (!context.performed)
                return;
            int selectedTool = int.Parse(context.control.name);

            if (_equippedTool == selectedTool)
            {
                _equippedTool = 0;
                OnToolUnEquip?.Invoke();
                return;
            }
            _equippedTool = selectedTool;
            OnToolEquip?.Invoke(_equippedTool);
        }
    }
}