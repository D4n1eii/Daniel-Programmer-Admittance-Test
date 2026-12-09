using NerdMonkeysPrototype.Enums;
using NerdMonkeysPrototype.Gameplay.Player;
using NerdMonkeysPrototype.Saves;
using System;
using UnityEngine;

namespace NerdMonkeysPrototype.Scenes
{
    public class GameSceneController : MonoBehaviour
    {

        #region Private Serializable Fields
        [SerializeField]
        private Player _playerPrefab;

    

        #endregion

        #region Messages
        void Start()
        {
            Player player = Instantiate(_playerPrefab);
            player.Initialize(SaveSystem.Instance.CurrentSave.PlayerData.CharacterType);
            player.name = SaveSystem.Instance.CurrentSave.PlayerData.CharacterType.ToString();
        }
        #endregion
    }
}