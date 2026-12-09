using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.__Scripts.UI
{
    public class ButtonAnimationCoordinator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        #region Private Serializable Fields
        #endregion


        #region Private Fields
        private bool _isHovered;
        private bool _isActive;
        #endregion


        #region Messages
        private void Awake()
        {

        }
        #endregion


        #region Button Implemented Methods
        public void OnPointerClick(PointerEventData eventData)
        {
            
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;

        }

        #endregion


        #region Private Coroutines

        #endregion
    }
}
