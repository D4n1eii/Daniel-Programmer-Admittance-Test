using PixelRPG.Animation;
using PixelRPG.Animation.Mobs;
using UnityEngine;
using ArcherState = MobStates.Archer;
public class ArcherAnimationController : GenericMobAnimationController<ArcherAI,ArcherState>
{
    [SerializeField] private ArcherAttack _archerAttack;

    protected override void OnEnable()
    {
        _archerAttack.WindupCompleted += TriggerAttackAfterWindUp;
        base.OnEnable();
    }


    protected override void OnDisable()
    {
        _archerAttack.WindupCompleted -= TriggerAttackAfterWindUp;
        base.OnDisable();
    }


    protected void TriggerAttackAfterWindUp()
    {
        if (_animator == null)
            return;

        _animator.SetTrigger(AnimatorHashes.Archer.Shoot);
    }


    protected override void HandleBehaviorStateChanged(ArcherState state)
    {
        
    }
}
