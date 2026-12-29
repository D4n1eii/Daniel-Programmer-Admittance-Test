using NerdMonkeysPrototype.Generated;
using PixelRPG.UI;
using UnityEngine;

namespace PixelRPG.UI.Mobs.Healthbar
{
    public class MobHealthBarSpawner : MonoBehaviour
    {
        [SerializeField] private MobHealthBar _healthBarPrefab;
        [SerializeField] private bool _isDamageable = true;

        private MobHealthBar _spawnedBar;

        private void Start()
        {
            if (!_isDamageable || _healthBarPrefab == null) return;

            _spawnedBar = Instantiate(_healthBarPrefab, transform.parent.transform);
            Canvas canvas = _spawnedBar.GetComponentInChildren<Canvas>(true);
            if (canvas != null)
            {
                Debug.Log("Setting it right");
                canvas.overrideSorting = true;
                canvas.sortingLayerName = LayerNames.UI;
                canvas.sortingOrder = 20;
            }
            _spawnedBar.Initialize(transform.parent.transform, _isDamageable);

        }

        private void OnDestroy()
        {
            if (_spawnedBar != null)
            {
                Destroy(_spawnedBar.gameObject);
            }
        }
    }
}