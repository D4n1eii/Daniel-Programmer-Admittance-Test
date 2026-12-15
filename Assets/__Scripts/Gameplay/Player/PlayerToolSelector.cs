using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelRPG.Gameplay.Player.Tool
{
    public class PlayerToolSelector : MonoBehaviour
    {
        #region Private Serializable Fields
        [SerializeField] private int _equippedTool = 0;
        #endregion

        #region Private Fields
        private PlayerToolAction _toolAction;

        #endregion
        #region Events
        public static event Action<int> OnToolEquip;
        public static event Action OnToolUnEquip;

        private void Awake() 
        {
            _toolAction = GetComponent<PlayerToolAction>(); 
        }
        #endregion
        public void SelectTool(InputAction.CallbackContext context)
        {
            if (_toolAction.IsBusy) return;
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