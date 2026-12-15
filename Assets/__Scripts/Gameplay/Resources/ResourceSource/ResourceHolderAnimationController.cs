using UnityEngine;

namespace PixelRPG.Animation.Resources.Holders
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public class ResourceHolderAnimationController : MonoBehaviour
    {
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void PlayHarvestAnimation()
        {
            _animator.SetTrigger("Harvest");
        }
    }
}