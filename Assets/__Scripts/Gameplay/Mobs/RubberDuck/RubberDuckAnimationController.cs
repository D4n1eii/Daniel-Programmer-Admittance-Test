using PixelRPG.Animation;
using PixelRPG.Animation.Mobs;
using UnityEngine;
using RubberDuckState = MobStates.RubberDuck;
public class RubberDuckAnimationController : GenericMobAnimationController<RubberDuckAI,RubberDuckState>
{
    protected override void Awake()
    {
        base.Awake();

    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }
    protected override void HandleBehaviorStateChanged(RubberDuckState state)
    {
        if (_animator == null)
            return;


        switch (state)
        {
            case RubberDuckState.StandIdle:

                _animator.SetBool(AnimatorHashes.RubberDuck.IsMoving, false);
                break;

            case RubberDuckState.Wandering:
                _animator.SetBool(AnimatorHashes.RubberDuck.IsMoving, true);
                break;
        }
    }
}
