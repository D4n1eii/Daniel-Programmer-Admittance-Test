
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
        private AudioClip _splashScreenAudioClip;
        #endregion

        #region Private Fields
        private CanvasFader _canvasFader;
        private CanvasGroup _canvasGroup;
        #endregion

       

        #region Message Methods
        public override void Start()
        {
            _canvasGroup = GetComponentInChildren<CanvasGroup>();
            _canvasFader = new CanvasFader(_canvasGroup,0.5f);
            base.Start();
            if (_splashScreenAudioClip != null)
            {
                _soundController.PlayOneShot(_splashScreenAudioClip);
            }
            StartCoroutine(SplashSequenceCoroutine());
        }

        #endregion


        #region Private Coroutines
        private IEnumerator SplashSequenceCoroutine()
        {
            yield return StartCoroutine(_canvasFader.FadeIn()); 
            yield return new WaitForSeconds(1f);                 
            yield return StartCoroutine(_canvasFader.FadeOut());  
            yield return new WaitForSeconds(1f);                 
            LoadScene(SceneNames.MainMenu);

        }
        #endregion
    }
}