
using UnityEngine;
using UnityEngine.UI;

namespace PixelRPG.UI
{
    public class HealthBar : MonoBehaviour
    {
        #region Private Serializable Fields

        [SerializeField] protected float _lerpSpeed = 0.01f;

        #endregion




        #region Protected Fields
        [SerializeField] protected Slider _healthSlider;
        [SerializeField]  protected Slider _easeHealthSlider;

        private Health _health;
        #endregion


        #region Messages

        private void Update()
        {
            _easeHealthSlider.value = Mathf.Lerp(_easeHealthSlider.value, _healthSlider.value, _lerpSpeed);
        }

        #endregion 

        public void Bind(Health health)
        {
            if (_health != null) _health.HealthChanged -= Refresh;
            _health = health;
            _health.HealthChanged += Refresh;

            foreach (Slider slider in new[] {_healthSlider,_easeHealthSlider})
            {
                slider.minValue = 0f;
                slider.maxValue = health.Max; 
                slider.value = health.Current;
            }
        }

        private void Refresh() => _healthSlider.value = _health.Current;


        protected virtual void OnDestroy()
        {
            if (_health != null) _health.HealthChanged -= Refresh;
        }
    }
}