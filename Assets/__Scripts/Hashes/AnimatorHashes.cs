using UnityEngine;

namespace PixelRPG.Animation
{
    public static class AnimatorHashes
    {
        public abstract class DroppedItem
        {
            public static readonly int IsDropped = Animator.StringToHash("IsDropped");
        }

        public class GoldDrop : DroppedItem
        {
            public static readonly int Shine = Animator.StringToHash("Shine");
        }
        public class MoveableEntity
        {
            public static readonly int IsMoving = Animator.StringToHash("isMoving");

        }
        public class Player : MoveableEntity
        {
            public static readonly int Tool = Animator.StringToHash("tool");
            public static readonly int Interact = Animator.StringToHash("interactFlag");
            public static readonly int HeldItem = Animator.StringToHash("heldItem");

        }

        public abstract class FriendlyMob : MoveableEntity
        {
            
        }
        public abstract class UnfriendlyMob : MoveableEntity
        {

        }
        public class Sheep : FriendlyMob
        {
            public static readonly int Meat = Animator.StringToHash("meat");

            public static readonly int IsEating = Animator.StringToHash("isEating");
        }

        public class Goblin : UnfriendlyMob
        {
            public static readonly int Attack = Animator.StringToHash("attackFlag");

        }

        public class Monk : FriendlyMob
        {

        }

    }
}