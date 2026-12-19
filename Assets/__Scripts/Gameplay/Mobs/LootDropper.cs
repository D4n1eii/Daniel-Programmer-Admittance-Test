using UnityEngine;

public class LootDropper : MonoBehaviour
{
    [SerializeField] private DropTable _dropTable;
    private Health _health;

    private void Awake()
    {
        _health = transform.parent.GetComponentInChildren<Health>();
    }

    private void OnEnable()
    {
        _health.Died += DropLoot;
    }

    private void OnDisable()
    {
        _health.Died -= DropLoot;
    }
    private void DropLoot()
    {
        foreach (Item item in _dropTable._items)
        {
            SpawnDrop(item);
        }
    }

    private void SpawnDrop(Item item)
    {
        GameObject drop = Instantiate(
            item._prefab,
            transform.position,
            Quaternion.identity
        );

        ConfigureDrop(drop, item);
    }

    private void ConfigureDrop(GameObject drop, Item item)
    {
        drop.name = item._name;

        drop.GetComponentInChildren<SpriteRenderer>().sprite = item._sprite;

        drop.GetComponent<ItemPickupInfo>()._item = item;

        Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Random.insideUnitCircle.normalized * 3f, ForceMode2D.Impulse);
    }
}
