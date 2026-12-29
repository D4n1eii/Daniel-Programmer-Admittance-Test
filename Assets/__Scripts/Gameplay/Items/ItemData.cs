using UnityEngine;



[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class ItemData : ScriptableObject
{
    public Sprite _sprite; 
    public GameObject _prefab;

    [Header("Animation")]
    public ItemType _itemType;
    public RuntimeAnimatorController _runtimeAnimator;

}
