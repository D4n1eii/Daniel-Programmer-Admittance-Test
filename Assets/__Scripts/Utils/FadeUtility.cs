using System.Collections;
using UnityEngine;
namespace NerdMonkeysPrototype.Utils
{
    public class FadeUtility : MonoBehaviour
    {
        #region Private Serializable Fields
        [SerializeField] private CanvasGroup _canvasGroup;
        #endregion
        #region Private Fields
        private float _fadeDuration = 2f;

        #endregion

        #region Message Methods

        #endregion

        public IEnumerator FadeOut()
        {
            yield return Fade(1f, 0f);
        }

        public IEnumerator FadeIn()
        {
            yield return Fade(0f, 1f);
        }


        #region Public Methods
        public IEnumerator Fade(float start, float end)
        {
            _canvasGroup.interactable = false;
            if (start < end)
            {
                float elapsedTime = 0f;
                while (elapsedTime < _fadeDuration)
                {
                    elapsedTime += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsedTime / _fadeDuration);
                    _canvasGroup.alpha = Mathf.Lerp(start, end, t);
                    yield return null;
                }
            }
            else
            {
                float elapsedTime = _fadeDuration;
                while (elapsedTime > 0f)
                {
                    elapsedTime -= Time.deltaTime;
                    float t = 1f - Mathf.Clamp01(elapsedTime / _fadeDuration);
                    _canvasGroup.alpha = Mathf.Lerp(start, end, t);
                    yield return null;
                }
            }
            _canvasGroup.alpha = end;
            _canvasGroup.interactable = true;

        }
        #endregion
    }
}