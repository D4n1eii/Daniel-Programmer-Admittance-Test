using UnityEngine;

namespace PixelRPG.UI.Mobs.Healthbar
{
    public class MobHealthBar : HealthBar
    {
        [SerializeField] private Vector3 _offset = new Vector3(0, 0.5f, 0);

        private Transform _mobTransform;

        public void Initialize(Transform mobTransform, bool isDamageable = true)
        {
            if (!isDamageable)
            {
                Destroy(gameObject);
                return;
            }

            _mobTransform = mobTransform;
            Bind(mobTransform.GetComponentInChildren<Health>());
            UpdatePosition();
        }

        private void LateUpdate()
        {
            if (_mobTransform != null) UpdatePosition();
        }

        private void UpdatePosition()
        {
            transform.position = _mobTransform.position + _offset;
        }
    }
}