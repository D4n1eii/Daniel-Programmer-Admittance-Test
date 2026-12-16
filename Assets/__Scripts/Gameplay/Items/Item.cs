using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]


public class Item : ScriptableObject
{
    public string _name;
    public Sprite _sprite;
    public GameObject _prefab;

    [Header("Animation")]
    public HeldItemId _heldItemId;
}
