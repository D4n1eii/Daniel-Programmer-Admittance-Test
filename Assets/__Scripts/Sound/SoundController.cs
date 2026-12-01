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

        private AudioSource audioSource;

        public float Volume
        {
            get => volume;
            set
            {
                volume = Mathf.Clamp01(value);
                if (audioSource != null)
                {
                    audioSource.volume = volume;
                }
            }
        }

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.volume = Mathf.Clamp01(volume);
        }

        private void OnValidate()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            if (audioSource != null)
            {
                audioSource.volume = Mathf.Clamp01(volume);
            }
        }

        public void PlayOneShot(AudioClip clip)
        {
            if (clip != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }

        public void Play(AudioClip clip)
        {
            if (clip != null)
            {
                audioSource.clip = clip;
                audioSource.loop = true;
                audioSource.volume = volume;
                audioSource.Play();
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