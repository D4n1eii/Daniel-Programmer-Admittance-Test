using UnityEngine;

namespace PixelRPG.Animation
{
    public static class AnimatorHashes
    {
        public static class Player
        {
            public static readonly int IsMoving = Animator.StringToHash("isMoving");
            public static readonly int Tool = Animator.StringToHash("tool");
            public static readonly int Interact = Animator.StringToHash("interactFlag");
            public static readonly int HeldItem = Animator.StringToHash("heldItem");



        }

        public static class Enemy
        {
            public static readonly int Meat = Animator.StringToHash("meat");

            public static readonly int IsMoving = Animator.StringToHash("isMoving");
            public static readonly int IsEating = Animator.StringToHash("isEating");


        }
    }
}