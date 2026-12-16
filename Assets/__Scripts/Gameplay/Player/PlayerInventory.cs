using System;
using System.Collections.Generic;
using UnityEngine;

public enum HeldItemId
{
    None = 0,
    Meat = 1,
    Gold = 2,
    Log = 3
}

[CreateAssetMenu(fileName = "PlayerInventory", menuName = "Scriptable Objects/PlayerInventory")]
public class PlayerInventory : ScriptableObject
{
    public List<Item> _items = new List<Item>(5);

    public Item _selectedItem;

    public event Action<Item> SelectedItemChanged;

    public void ClearInventory()
    {
        _items.Clear();
    }

    public bool AddItem(Item item)
    {
        if (item == null || _items.Count >= 5)
            return false;

        _items.Add(item);
        SelectedItemChanged?.Invoke(item);
        return true;
    }
}
