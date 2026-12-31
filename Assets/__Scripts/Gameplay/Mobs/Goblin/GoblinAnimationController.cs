using PixelRPG.Animation;
using PixelRPG.Animation.Mobs;
using UnityEngine;
using GoblinState = MobStates.Goblin;

public class GoblinAnimationController : GenericMobAnimationController<GoblinAI, GoblinState>
{
    [SerializeField] private GoblinAttack _goblinAttack;

    protected override void OnEnable()
    {
        _goblinAttack.WindupCompleted += TriggerAttackAfterWindUp;
        base.OnEnable();

    }


    protected override void OnDisable()
    {
        _goblinAttack.WindupCompleted -= TriggerAttackAfterWindUp;
        base.OnDisable();
    }


    protected void TriggerAttackAfterWindUp()
    {
        if (_animator == null)
            return;
        _animator.SetTrigger(AnimatorHashes.Goblin.Attack);
    }


    protected override void HandleBehaviorStateChanged(GoblinState state)
    {
        if (_animator == null)
            return;

        switch (state)
        {
            case GoblinState.StandIdle:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, false);
                break;

            case GoblinState.Wandering:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, true);
                break;

            case GoblinState.Attacking:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, false);
                break;

            case GoblinState.Persecuting:
                _animator.SetBool(AnimatorHashes.Goblin.IsMoving, true);
                break;
        }
    }
} 
