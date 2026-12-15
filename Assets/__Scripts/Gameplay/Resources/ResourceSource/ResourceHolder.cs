using PixelRPG.Animation.Resources.Holders;
using UnityEngine;


namespace PixelRPG.Gameplay.Resources.Holders
{
    [RequireComponent(typeof(ResourceHolderAnimationController))]
    public abstract class ResourceHolder : MonoBehaviour
    {
        #region Protected Fields
        protected int _hitCount = 5;
        protected ResourceHolderAnimationController _resourceHolderAnimationController;

        #endregion


        #region Messages
        private void Awake()
        {
            _resourceHolderAnimationController = GetComponent<ResourceHolderAnimationController>();
        }
        #endregion
        #region Implemented Methods
        public abstract void Harvest();
        #endregion
    }
}