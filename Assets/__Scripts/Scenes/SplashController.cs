
using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Utils;
using System.Collections;
using UnityEngine;


namespace NerdMonkeysPrototype.Scenes
{
    public class SplashSceneController : SceneController
    {

        #region Private Serializable Fields
        [SerializeField]

        #endregion
        #region Private Fields

        private AudioClip _splashScreenAudioClip;

     
        private CanvasGroup _canvasGroup;
        #endregion

       

        #region Message Methods
        public override void Start()
        {
            _canvasGroup = GetComponentInChildren<CanvasGroup>();
            if (!_canvasGroup)
            {
                Debug.Log("Canvas Group not found.");
            }
           
            base.Start();
            _soundController.PlayOneShot(_splashScreenAudioClip);
            StartCoroutine(SplashTransition());
        }


        #endregion


        #region Coroutines
        private IEnumerator SplashTransition()
        {
            yield return StartCoroutine(_fadeUtility.FadeIn());

            yield return new WaitForSeconds(2f);

            yield return StartCoroutine(_fadeUtility.FadeOut());

            base.LoadScene(SceneNames.MainMenu);
        }
        #endregion
    }
}