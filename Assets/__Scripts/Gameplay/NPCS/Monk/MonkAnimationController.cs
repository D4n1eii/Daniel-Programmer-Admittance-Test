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
                case MonkState.StandIdle:
                    _animator.SetBool(AnimatorHashes.Monk.IsMoving, false);
                    break;

                case MonkState.Wandering:
                    _animator.SetBool(AnimatorHashes.Monk.IsMoving, true);
                    break;
            }
        }


    }

}