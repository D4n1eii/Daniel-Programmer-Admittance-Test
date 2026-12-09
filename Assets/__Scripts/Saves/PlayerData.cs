using System;
using NerdMonkeysPrototype.Enums;
using UnityEditor.Animations;
using UnityEngine;

namespace NerdMonkeysPrototype.Saves
{
    [Serializable]
    public class PlayerData
    {
        public CharacterType CharacterType;

        public AnimatorStateMachine StateMachine;

    }
}