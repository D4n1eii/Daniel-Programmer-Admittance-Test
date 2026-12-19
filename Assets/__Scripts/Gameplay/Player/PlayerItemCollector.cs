using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private PlayerInventory _playerInventory;
    public PlayerInventory PlayerInventory => _playerInventory;
    private ItemPickupInfo _nearbyPickup;

    [SerializeField] private float _followSpeed = 3f; 
    [SerializeField] private float _collectDistance = 0.15f;

    public bool GrabItem(Item item)
    {
        if (item == null || _playerInventory == null || _playerInventory._items == null)
            return false;

        bool added = _playerInventory.AddItem(item);
        return added;
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.performed || _nearbyPickup == null) return;

        Item item = _nearbyPickup._item;
        GameObject pickupObject = _nearbyPickup.gameObject;
        if (GrabItem(item))
        {
            _nearbyPickup = null;
            _playerInventory._selectedItem = item;
           
            StartCoroutine(MoveItemTowardsAndCleanUpCoroutine(pickupObject));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        ItemPickupInfo itemPickupable = other.GetComponent<ItemPickupInfo>();


        if (itemPickupable != null)
            _nearbyPickup = itemPickupable;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ItemPickupInfo itemPickupable = other.GetComponent<ItemPickupInfo>();
        if (itemPickupable)
        {
            if (_nearbyPickup == itemPickupable)
            {
                _nearbyPickup = null;
            }
        }   
    }

    private IEnumerator MoveItemTowardsAndCleanUpCoroutine(GameObject item)
    {
        SpriteRenderer spriteRenderer = item.GetComponent<SpriteRenderer>();
        Transform itemTransform = item.transform;
        float startDistance = Mathf.Max(Vector2.Distance(itemTransform.position, transform.position), 0.0001f);
        while (item != null)
        {
            float currentDistance = Vector2.Distance(itemTransform.position, transform.position);
            if (currentDistance <= _collectDistance)
                break;

            float t = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
            itemTransform.position = Vector3.Lerp(itemTransform.position, transform.position, t);

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = Mathf.Clamp01(currentDistance / startDistance);
                spriteRenderer.color = color;
            }

            yield return null;
        }

        if (item != null)
        {
            Destroy(item);
        }
    }
}
