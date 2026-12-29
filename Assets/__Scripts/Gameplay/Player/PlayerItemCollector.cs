using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private PlayerInventory _playerInventory;
    public PlayerInventory PlayerInventory => _playerInventory;
    private List<WorldItem> _nearbyWorldItems;

    [SerializeField] private float _followSpeed = 3f; 
    [SerializeField] private float _collectDistance = 0.15f;


    private void Awake()
    {
        _nearbyWorldItems = new List<WorldItem>();
    }
    public bool GrabItem(ItemData item)
    {
        if (item == null || _playerInventory == null || _playerInventory._items == null)
            return false;

        bool added = _playerInventory.AddItem(item);
        return added;
    }

    

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.performed ) return;

        if (_nearbyWorldItems.Count == 0) return;

        WorldItem closest = _nearbyWorldItems[0];
        float maxDistance = float.PositiveInfinity;
        foreach (WorldItem worldItem in _nearbyWorldItems)
        {
            var distance = Vector2.Distance(worldItem.transform.position, transform.position);
            if (distance < maxDistance)
            {
                maxDistance = distance;
                closest = worldItem;
            }
        }

        if (GrabItem(closest._item))
        {
            _playerInventory._selectedItem = closest._item;

            StartCoroutine(MoveItemTowardsAndCleanUpCoroutine(closest.gameObject));
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        WorldItem worldItem = other.GetComponent<WorldItem>();

        if (worldItem != null)
        {
            if (!_nearbyWorldItems.Contains(worldItem))
            {
                _nearbyWorldItems.Add(worldItem);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        WorldItem worldItem = other.GetComponent<WorldItem>();
        if (worldItem)
        {
            _nearbyWorldItems.Remove(worldItem);
        }   
    }

    private IEnumerator MoveItemTowardsAndCleanUpCoroutine(GameObject item)
    {
        SpriteRenderer spriteRenderer = item.GetComponentInChildren<SpriteRenderer>();
        Transform itemTransform = item.transform;
        float startDistance = Mathf.Max(Vector2.Distance(itemTransform.position, transform.position), 0.0001f);
        float fadeDuration = 2f;
        float startAlpha = spriteRenderer.color.a;
        float elapsedTime = 0;

        while (item != null)
        {
            float currentDistance = Vector2.Distance(itemTransform.position, transform.position);
            if (currentDistance <= _collectDistance)
                break;

            float t = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
            itemTransform.position = Vector3.Lerp(itemTransform.position, transform.position, t);
            elapsedTime += t;
            float progress = Mathf.Clamp01(elapsedTime / fadeDuration);
            Color color = spriteRenderer.color;
            color.a = Mathf.Lerp(startAlpha, 0, progress);
            spriteRenderer.color = color;

            yield return null;
        }

        if (item != null)
        {
            Destroy(item);
        }
    }
}
