using NerdMonkeysPrototype.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NerdMonkeysPrototype.UI
{
    [RequireComponent(typeof(Button))]
    public class ButtonSoundEmitter : MonoBehaviour
    {

        #region Private Serializable Fields
        [SerializeField] private AudioClip _clickSound;
        #endregion

        #region Private Fields
        private Button _button;
        private SoundController _soundController;

        #endregion

        private void Awake()
        {
            _button = GetComponent<Button>();
            _soundController = SoundController.FindSoundController();
            if (!_soundController)
            {
                Debug.Log("Sound Controller not found.");
            }
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(HandleClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick()
        {
            if (!_clickSound)
            {
                return;
            }
            _soundController.PlayOneShot(_clickSound);
        }
    }
}