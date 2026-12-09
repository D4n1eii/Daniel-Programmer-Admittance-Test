using NerdMonkeysPrototype.Enums;
using NerdMonkeysPrototype.Gameplay.CharacterClasses;
using UnityEngine;

public static class ClassFactory 
{
    public static PlayerClass CreatePlayer(CharacterType type)
    {
        switch (type)
        {
            case CharacterType.Archer:
                return new Archer();
            case CharacterType.Lancer:
                return new Lancer();
            case CharacterType.Monk:
                return new Monk();
            case CharacterType.Pawn:
                return new Pawn();
            case CharacterType.Warrior:
                return new Warrior();
            default:
                Debug.LogWarning("Returning a NULL object from factory.");
                return null;
        }
    }
}
