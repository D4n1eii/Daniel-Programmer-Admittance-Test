using PixelRPG.Animation;
using PixelRPG.Animation.Mobs;
using GoblinState = MobStates.Goblin;

public class GoblinAnimationController : GenericMobAnimationController<GoblinAI, GoblinState>
{
    protected override void HandleBehaviorStateChanged(GoblinState state)
    {
        if (_animator == null)
            return;

        switch (state)
        {
            case GoblinState.Idle:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, false);
                break;

            case GoblinState.Wandering:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, true);
                break;

            case GoblinState.Attacking:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, false);
                _animator.SetTrigger(AnimatorHashes.Goblin.Attack);
                break;
        }
    }
} 
