using NerdMonkeysPrototype.Enums;
using UnityEngine;

namespace NerdMonkeysPrototype.Gameplay.CharacterClasses
{
    public abstract class PlayerClass
    {
        #region Private Fields
        private CharacterType _characterType;

        #endregion


        #region Properties
        public CharacterType CharacterType { get; set; }

        #endregion
    }
}