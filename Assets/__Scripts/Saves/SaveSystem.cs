using UnityEngine;
using System.IO;
using NerdMonkeysPrototype.Gameplay.Player;
namespace NerdMonkeysPrototype.Saves
{
    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }

        public SaveData CurrentSave { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void CreateNewSave()
        {
            CurrentSave = new SaveData();
        }
    }
} 