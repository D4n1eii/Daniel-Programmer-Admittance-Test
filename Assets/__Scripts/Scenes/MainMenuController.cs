using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Sound;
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



        #endregion
        #region Messages

        public override void Start()
        {
            _canvasGroup = GetComponentInChildren<CanvasGroup>();
            if (!_canvasGroup)
            {
                Debug.Log("Canvas Group not found.");
            }
            base.Start();
            _soundController.Play(_fireCracklingAudioClip);
            StartCoroutine(MenuTransitionCoroutine());

        }
        #endregion

        #region Public Methods
        public void LoadCharacterSelection()
        {
            StartCoroutine(CharacterSelectionTransitionCoroutine());
        }

        #endregion 

        #region Coroutines
        private IEnumerator MenuTransitionCoroutine()
        {
            yield return StartCoroutine(_fadeUtility.FadeIn());

            yield return new WaitForSeconds(2f);
        }

        private IEnumerator CharacterSelectionTransitionCoroutine()
        {
            yield return StartCoroutine(_fadeUtility.FadeOut());

            yield return new WaitForSeconds(2f);
            LoadScene(SceneNames.CharacterSelection);
            _soundController.StopAudio();
        }
        #endregion

    }
}