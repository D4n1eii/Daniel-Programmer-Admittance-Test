using NerdMonkeysPrototype.Enums;
using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Saves;
using NerdMonkeysPrototype.UI;
using NerdMonkeysPrototype.Utils;
using System;
using System.Collections;
using UnityEngine;
namespace NerdMonkeysPrototype.Scenes {
    public class CharacterSelectionController : SceneController
    {
        #region Private Serializable Fields
        [SerializeField]
        private AudioClip _characterSelectionAudioClip;


        [SerializeField]
        private CanvasGroup _confirmationCanvasGroup;


        [SerializeField]
        private CanvasGroup _mainCanvasGroup;
        #endregion

        #region Private Fields

        private CanvasFader _mainCanvasFader;

        private CanvasFader _confirmationCanvasFader;



        private Action<CharacterType> _onCharacterSelected;
        private CharacterCard[] _characterCards;

        private CharacterType _characterType;

        #endregion

        #region Messages

        public override void Start()
        {
            base.Start();

            _mainCanvasFader = new CanvasFader(_mainCanvasGroup);
            _confirmationCanvasFader = new CanvasFader(_confirmationCanvasGroup);
            _characterCards = GetComponentsInChildren<CharacterCard>();

            _soundController.PlayOneShot(_characterSelectionAudioClip);
            StartCoroutine(_mainCanvasFader.FadeIn(BindCharacterCards));
        }




        #endregion

        #region Private Methods
        private void BindCharacterCards()
        {
            if (_characterCards == null) return;

            foreach (var card in _characterCards)
            {
                if (card != null)
                {
                    card.OnCardClicked -= OpenConfirmationPanel;
                    card.OnCardClicked += OpenConfirmationPanel;
                }
            }
        }

        private void OpenConfirmationPanel(CharacterType type)
        {
            _characterType = type;
            LoadConfirmationPanel();
        }


        public void CloseConfirmationPanel()
        {
            UnloadConfirmationPanel();
        }
        #endregion



        #region Public Methods



        public void LoadConfirmationPanel()
        {
            StartCoroutine(LoadConfirmationPanelCoroutine());
        }

        public void UnloadConfirmationPanel()
        {
            StartCoroutine(UnloadConfirmationPanelCoroutine());
        }

        public void LoadMainMenu()
        {
            StartCoroutine(LoadMainMenuCoroutine());
        }

        public void LoadGame()
        {
            StartCoroutine(StartNewGameCoroutine());
        }

        #endregion

        #region Coroutines
 
        private IEnumerator LoadConfirmationPanelCoroutine()
        {
            _mainCanvasGroup.interactable = false;
            _mainCanvasGroup.blocksRaycasts = false;
            _mainCanvasGroup.alpha = 0.5f;

            _confirmationCanvasGroup.gameObject.SetActive(true);
            _confirmationCanvasGroup.blocksRaycasts = true;

            yield return StartCoroutine(_confirmationCanvasFader.FadeIn());
        }

        private IEnumerator UnloadConfirmationPanelCoroutine()
        {
            _confirmationCanvasGroup.blocksRaycasts = false;
            yield return StartCoroutine(_confirmationCanvasFader.FadeOut());
            _confirmationCanvasGroup.gameObject.SetActive(false);
            
            _mainCanvasGroup.alpha = 1f;
            _mainCanvasGroup.interactable = true;
            _mainCanvasGroup.blocksRaycasts = true;
        }

        private IEnumerator LoadMainMenuCoroutine()
        {
            _characterType = 0;
            yield return StartCoroutine(_mainCanvasFader.FadeOut());
            LoadScene(SceneNames.MainMenu);
        }

        private IEnumerator StartNewGameCoroutine()
        {
            _soundController.StopAudio();
            SaveSystem.Instance.CreateNewSave();
            SaveSystem.Instance.CurrentSave.PlayerData.CharacterType = _characterType;
            yield return StartCoroutine(_confirmationCanvasFader.FadeOut());
            yield return StartCoroutine(_mainCanvasFader.FadeOut());
            LoadScene(SceneNames.Game);
        }

        #endregion

    }
}