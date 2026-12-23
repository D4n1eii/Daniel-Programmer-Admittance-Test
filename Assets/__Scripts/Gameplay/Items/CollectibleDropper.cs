using UnityEngine;

public abstract class CollectibleDropper : MonoBehaviour
{
    [SerializeField] private DropTable _dropTable;
    [SerializeField] private float _dropImpulse = 3f;

    protected virtual void OnEnable()
    {
        Subscribe();
    }

    protected virtual void OnDisable()
    {
        Unsubscribe();
    }

    protected abstract void Subscribe();
    protected abstract void Unsubscribe();


    protected void DropCollectibles()
    {

        if (_dropTable == null || _dropTable._items == null) return;


        foreach (Item item in _dropTable._items)
        {
            if (item == null || item._prefab == null) continue;
            SpawnDrop(item);
        }
    }


    private void SpawnDrop(Item item)
    {
        GameObject drop = Instantiate(item._prefab, transform.position, Quaternion.identity);
        ConfigureDrop(drop, item);
    }

    private void ConfigureDrop(GameObject drop, Item item)
    {
        drop.name = item._name;

        SpriteRenderer spriteRenderer = drop.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
            spriteRenderer.sprite = item._sprite;

        if (drop.TryGetComponent(out ItemPickupInfo pickupInfo))
            pickupInfo._item = item;

        PropelItem(drop);
    }

    private void PropelItem(GameObject drop)
    {
        if (drop.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Random.insideUnitCircle.normalized * _dropImpulse, ForceMode2D.Impulse);
        }
    }
}
