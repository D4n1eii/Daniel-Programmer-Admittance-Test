using System;
using UnityEngine;

[CreateAssetMenu(menuName = "PopUps/Signal Sprite Catalog")]
public class SignalSpriteCatalog : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public SignalType Type;
        public Sprite Sprite;
    }

    [SerializeField] private Entry[] _entries;

    public Sprite GetSprite(SignalType type)
    {
        for (int i = 0; i < _entries.Length; i++)
        {
            if (_entries[i].Type == type)
            {
                return _entries[i].Sprite;
            }
        }
        return null;

    }
}
