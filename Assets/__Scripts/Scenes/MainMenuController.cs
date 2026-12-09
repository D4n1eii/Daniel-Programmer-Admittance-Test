using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Sound;
using NerdMonkeysPrototype.Utils;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NerdMonkeysPrototype.Scenes
{
    public class MainMenuController : SceneController
    {
        #region Private Serializable Fields
        [SerializeField]
        private AudioClip _fireCracklingAudioClip;
        #endregion


        #region Private Fields

        private CanvasGroup _canvasGroup;

        private CanvasFader _canvasFader;


        #endregion
        #region Messages

        public override void Start()
        {
            base.Start();
            _canvasGroup = GetComponentInChildren<CanvasGroup>();

            _canvasFader = new CanvasFader(_canvasGroup,2f);

            _soundController.Play(_fireCracklingAudioClip);

            StartCoroutine(_canvasFader.FadeIn());

        }
        #endregion

        #region Public Methods
        public void LoadCharacterSelection()
        {
            StartCoroutine(CharacterSelectionTransitionCoroutine());
        }

        #endregion 

        #region Coroutines
        private IEnumerator CharacterSelectionTransitionCoroutine()
        {
            yield return StartCoroutine(_canvasFader.FadeOut());
            LoadScene(SceneNames.CharacterSelection);
        }
        #endregion

    }
}