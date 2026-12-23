using UnityEngine;
using MonkState = MobStates.Monk;
namespace PixelRPG.Animation.Mobs.Sheep
{

    public class MonkAnimationController : GenericMobAnimationController<MonkAI,MonkState>
    {

        protected override void HandleBehaviorStateChanged(MonkState state)
        {
            if (_animator == null)
                return;

            switch (state)
            {
                case MonkState.Idle:
                    _animator.SetBool(AnimatorHashes.Enemy.IsMoving, false);
                    break;

                case MonkState.Wandering:
                    _animator.SetBool(AnimatorHashes.Enemy.IsMoving, true);
                    break;
            }
        }


    }

}