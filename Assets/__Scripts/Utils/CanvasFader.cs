using System;
using System.Collections;
using UnityEngine;
namespace NerdMonkeysPrototype.Utils
{
    public class CanvasFader
    {
        #region Private Serializable Fields
        [SerializeField] private CanvasGroup _canvasGroup;
        #endregion
        #region Private Fields
        private float _fadeDuration;

        public event Action OnFadeCompleted;
        #endregion

        #region Constructors
        public CanvasFader(CanvasGroup canvasGroup, float fadeDuration = 1f)
        {
            _canvasGroup = canvasGroup;
            _fadeDuration = fadeDuration;
        }
        #endregion

        #region Public Methods
        public void ClearEvents()
        {
            OnFadeCompleted = null;
        }
        #endregion


        #region Public Coroutines
        public IEnumerator FadeOut(Action onComplete = null) => Fade(1f, 0f, onComplete);
        public IEnumerator FadeIn(Action onComplete = null) => Fade(0f, 1f, onComplete);

        public IEnumerator Fade(float start, float end, Action onComplete = null)
        {
            if (_canvasGroup == null) yield break;

            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.alpha = start;

            float elapsedTime = 0f;
            while (elapsedTime < _fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / _fadeDuration);
                _canvasGroup.alpha = Mathf.Lerp(start, end, t);
                yield return null;
            }

            _canvasGroup.alpha = end;
            bool isVisible = end > 0f;
            _canvasGroup.interactable = isVisible;
            _canvasGroup.blocksRaycasts = isVisible;
            onComplete?.Invoke();
            OnFadeCompleted?.Invoke();
        }


        #endregion
    }
}