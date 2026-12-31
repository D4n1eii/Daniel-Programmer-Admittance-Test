using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSpriteCatalog", menuName = "Scriptable Objects/ProjectileSpriteCatalog")]
public class ProjectileSpriteCatalog : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public ProjectileType Type;
        public Sprite Sprite;
    }

    [SerializeField] private Entry[] _entries;

    public Sprite GetSprite(ProjectileType type)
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
