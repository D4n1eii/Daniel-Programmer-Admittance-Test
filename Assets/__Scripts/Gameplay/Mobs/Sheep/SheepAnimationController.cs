using PixelRPG.Animation;
using PixelRPG.Animation.Mobs;
using SheepState = MobStates.Sheep;

public class SheepAnimationController : GenericMobAnimationController<SheepAI, SheepState>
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
    protected override void HandleBehaviorStateChanged(SheepState state)
    {
        if (_animator == null)
            return;


        switch (state)
        {
            case SheepState.StandIdle:

                _animator.SetBool(AnimatorHashes.Sheep.IsMoving, false);
                _animator.SetBool(AnimatorHashes.Sheep.IsEating, false);
                break;

            case SheepState.Wandering:
                _animator.SetBool(AnimatorHashes.Sheep.IsMoving, true);
                _animator.SetBool(AnimatorHashes.Sheep.IsEating, false);
                break;

            case SheepState.EatingGrass:

                _animator.SetBool(AnimatorHashes.Sheep.IsMoving, false);
                _animator.SetBool(AnimatorHashes.Sheep.IsEating, true);
                break;
        }
    }
}
