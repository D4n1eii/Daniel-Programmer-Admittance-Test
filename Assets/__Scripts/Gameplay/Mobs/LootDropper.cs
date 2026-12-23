using UnityEngine;

public class LootDropper : CollectibleDropper
{

    [SerializeField] private Health _health;

    protected override void Subscribe()
    {
        if (_health != null)
            _health.Died += DropCollectibles;
    }

    protected override void Unsubscribe()
    {
        if (_health != null)
            _health.Died -= DropCollectibles;
    }
}
