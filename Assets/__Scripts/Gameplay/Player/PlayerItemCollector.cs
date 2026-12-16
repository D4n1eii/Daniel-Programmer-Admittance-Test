using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;
using Color = UnityEngine.Color;

public class ItemCollector : MonoBehaviour
{
    private Collider2D _collider2D;
    [SerializeField] private PlayerInventory _playerInventory;

    public PlayerInventory PlayerInventory => _playerInventory;

    private ItemPickupable _nearbyPickup;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();   
    }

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
            StartCoroutine(CleanUpCoroutine(pickupObject));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ItemPickupable itemPickupable = other.GetComponent<ItemPickupable>();
        if (itemPickupable)
        {
            _nearbyPickup = itemPickupable;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ItemPickupable itemPickupable = other.GetComponent<ItemPickupable>();
        if (itemPickupable)
        {
            if (_nearbyPickup == itemPickupable)
            {
                _nearbyPickup = null;
            }
        }
        
    }

    public IEnumerator CleanUpCoroutine(GameObject droppedItem)
    {
        if (droppedItem == null) yield break;

        SpriteRenderer spriteRenderer = droppedItem.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Destroy(droppedItem);
            yield break;
        }

        Color color = spriteRenderer.color;
        float startAlpha = color.a;
        float elapsedTime = 0f;

        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, 0f, elapsedTime / 1f);
            spriteRenderer.color = color;

            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        if (droppedItem)
        {
            Destroy(droppedItem);
        }
    }
}
