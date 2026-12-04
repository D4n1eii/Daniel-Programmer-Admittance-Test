using UnityEngine;

// CLASS BORROWED FROM UDEMY COURSE 
// Adapted to work for the current project

namespace NerdMonkeysPrototype.Sound
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundController : MonoBehaviour
    {
        [SerializeField]
        [Range(0f, 4f)]
        private float volume = 0.4f;

        private AudioSource _audioSource;

        public float Volume
        {
            get => volume;
            set
            {
                volume = Mathf.Clamp01(value);
                if (_audioSource != null)
                {
                    _audioSource.volume = volume;
                }
            }
        }

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.volume = Mathf.Clamp01(volume);
        }

        private void OnValidate()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
            }

            if (_audioSource != null)
            {
                _audioSource.volume = Mathf.Clamp01(volume);
            }
        }

        public void PlayOneShot(AudioClip clip)
        {
            if (clip != null)
            {

                _audioSource.PlayOneShot(clip, volume);
            }
        }

        public void Play(AudioClip clip)
        {
            if (clip != null)
            {
                _audioSource.clip = clip;
                _audioSource.loop = true;
                _audioSource.volume = volume;
                _audioSource.Play();
            }
        }

        public void StopAudio()
        {
            if (_audioSource != null)
            {
                _audioSource.Stop();
            }
        }

        public static SoundController FindSoundController()
        {
            var soundController = FindAnyObjectByType<SoundController>();
            if (!soundController)
            {
                Debug.Log("Couldn't find sound controller.");
            }

            return soundController;
        }
    }
}