using System;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    None = 0,
    Meat = 1,
    Gold = 2,
    Wood = 3,

    Rock = 4

      
}

[CreateAssetMenu(fileName = "PlayerInventory", menuName = "Scriptable Objects/PlayerInventory")]
public class PlayerInventory : ScriptableObject
{
    public List<ItemData> _items = new List<ItemData>(5);

    public ItemData _selectedItem;

    public event Action<ItemData> SelectedItemChanged;

    public void ClearInventory()
    {
        _items.Clear();
    }

    public bool AddItem(ItemData item)
    {
        if (item == null || _items.Count >= 5)
            return false;

        _items.Add(item);
        SelectedItemChanged?.Invoke(item);
        return true;
    }
}
