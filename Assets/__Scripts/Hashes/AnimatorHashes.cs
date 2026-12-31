using UnityEngine;

namespace PixelRPG.Animation
{
    public static class AnimatorHashes
    {
        public abstract class DroppedItem
        {
            public static readonly int Transition = Animator.StringToHash("Transition");
        }

        public class GoldDrop : DroppedItem
        {
        }

        public class MeatDrop : DroppedItem
        {
        }

        public class WoodDrop : DroppedItem
        {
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
            public static readonly int IsEating = Animator.StringToHash("isEating");
        }

        public class RubberDuck : FriendlyMob
        {

        }

        public class Goblin : UnfriendlyMob
        {
            public static readonly int Attack = Animator.StringToHash("attackFlag");

        }

        public class Monk : FriendlyMob
        {

        }

        public class Archer : FriendlyMob
        {
            public static readonly int Shoot = Animator.StringToHash("shootFlag");

        }


        public abstract class ResourceHolder
        {

        }

        public class EverGreenSource : ResourceHolder
        {
            public static readonly int Blow = Animator.StringToHash("Blow");

        }

        public class GoldRockSource : ResourceHolder
        {
            public static readonly int Shine = Animator.StringToHash("Shine");

        }

        public abstract class Decoration
        {

        }

        public class Bush : Decoration
        {
            public static readonly int Blow = Animator.StringToHash("Blow");

            public static readonly int HasTargets = Animator.StringToHash("HasTargets");
        }

        public class WaterRock : Decoration
        {
            public static readonly int Buoy = Animator.StringToHash("Buoy");

        }

        public class Cloud : Decoration
        {
            public static readonly int Float = Animator.StringToHash("Float");

        }

    }
}