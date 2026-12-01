
using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Sound;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using NerdMonkeysPrototype.Sound;
using TMPro;

namespace NerdMonkeysPrototype.Scenes
{
    public class SplashSceneController : MonoBehaviour
    {

        #region private fields
        [SerializeField]
        [Range(0.5f, 6)]
        private float _sceneTransitionDuration = 2f;


        [SerializeField]
        [Range(2f, 3f)]
        private float _splashImageBackgroundFadeIn = 4f;

        private Image _splashImageBackground;


        [SerializeField]
        private AudioClip _fadeInAudioClip;


        private Image _swordImage;
        private TextMeshPro _swordText;
        private TextMeshPro _creatorText;



        private SoundController _soundController;
        #endregion


        #region Private Methods
        private void Start()
        {
            _splashImageBackground = GetComponentInChildren<Image>();
            if (!_splashImageBackground)
            {
                Debug.Log("Splash Image Background not found.");
            }

            _soundController = SoundController.FindSoundController();
            if (!_soundController)
            {
                Debug.Log("Sound Controller not found.");
            }



            StartCoroutine(LoadSplashImageBackground());
            StartCoroutine(LoadMainMenuCoroutine());
        }

        #endregion
        #region Coroutines
        private IEnumerator LoadMainMenuCoroutine()
        {
            yield return new WaitForSeconds(_sceneTransitionDuration);
            SceneManager.LoadSceneAsync(SceneNames.MainMenu);
        }

        private IEnumerator LoadSplashImageBackground()
        {
            _soundController.PlayOneShot(_fadeInAudioClip);
            float elapsedTime = 0f;
            Color color = _splashImageBackground.color;
            while (elapsedTime < _splashImageBackgroundFadeIn)
            {
                elapsedTime += Time.deltaTime;
                color.a = Mathf.Lerp(0f, 1f, elapsedTime / _splashImageBackgroundFadeIn);
                _splashImageBackground.color = color;
                yield return null;
            }
            
        }
        #endregion

    }
}