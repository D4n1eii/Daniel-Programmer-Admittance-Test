using UnityEngine;

public class ResourceDropper : CollectibleDropper
{
    [SerializeField] private ResourceHealth _resourceHealth;

    protected override void Subscribe()
    {
        if (_resourceHealth != null)
            _resourceHealth.Depleted += DropCollectibles;
    }

    protected override void Unsubscribe()
    {
        if (_resourceHealth != null)
            _resourceHealth.Depleted -= DropCollectibles;
    }
}
