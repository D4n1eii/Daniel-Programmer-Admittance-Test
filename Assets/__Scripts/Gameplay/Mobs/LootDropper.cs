using UnityEngine;
using static PixelRPG.Animation.AnimatorHashes;

public class LootDropper : MonoBehaviour
{
    [SerializeField] private DropTable _dropTable;
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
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
            GameObject drop = Instantiate(item._prefab, transform.position, Quaternion.identity);
            drop.name = item._name;

            SpriteRenderer spriteRenderer = drop.GetComponentInChildren<SpriteRenderer>();
            spriteRenderer.sprite = item._sprite;

            Rigidbody2D rigidBody2D = drop.GetComponent<Rigidbody2D>();

            rigidBody2D.linearVelocity = Vector2.zero;

            rigidBody2D.AddForce(Random.insideUnitCircle.normalized * 3f, ForceMode2D.Impulse);
        }
    }
}
