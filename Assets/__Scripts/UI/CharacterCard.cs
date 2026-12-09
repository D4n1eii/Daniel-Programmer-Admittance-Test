using NerdMonkeysPrototype.Enums;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace NerdMonkeysPrototype.UI
{
    public class CharacterCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {

        #region Private Fields
        [SerializeField] private CharacterType _classType;

        #endregion


        #region Private Fields


        private Transform[] _elements;

        private Graphic[] _graphics;

        private float _highlightScaleFactor = 0.85f;
        #endregion

        #region Properties

        public CharacterType CharacterType { get; set; }
        #endregion


        #region Messages
        private void Start()
        {
            _elements = GetComponentsInChildren<Transform>();
            _graphics = GetComponentsInChildren<Graphic>();
            foreach(Graphic graphic in _graphics)
            {
                graphic.color *= _highlightScaleFactor;
            }
        }
        #endregion


        #region Events

        public event Action<CharacterType> OnCardClicked;
        #endregion

        #region Button Implemented Methods
        public void OnPointerClick(PointerEventData eventData)
        {
            OnCardClicked?.Invoke(_classType);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            
            

        }

        public void OnPointerExit(PointerEventData eventData)
        {

            

        }
        #endregion

        #region Coroutines

        

        #endregion
    }
} 