using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using ArcherSate = MobStates.Archer;
public class ArcherAI : BaseEntityAI<ArcherSate>
{
    private IdleBehaviour _idleBehaviour;
    private CyclicAttackBehaviour _cyclicAttackBehaviour;
    private ThreatDetector _threatDetector;

    protected override void Start()
    {
        base.Start();
        SetActiveBehavior(_idleBehaviour);

    }
    protected override void Awake()
    {
        base.Awake();
        _idleBehaviour = GetBehaviour<IdleBehaviour>();
        _cyclicAttackBehaviour = GetBehaviour<CyclicAttackBehaviour>();
        _threatDetector = GetComponent<ThreatDetector>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _idleBehaviour.IdleCompleted += HandleIdleCompleted;
        _cyclicAttackBehaviour.AttackCycleCompleted += HandleCyclicAttackCompleted;
        _threatDetector.TargetAcquired += HandleTargetAcquired;
        _threatDetector.TargetLost += HandleTargetLost;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _idleBehaviour.IdleCompleted -= HandleIdleCompleted;
        _cyclicAttackBehaviour.AttackCycleCompleted -= HandleCyclicAttackCompleted;
        _threatDetector.TargetAcquired -= HandleTargetAcquired;
        _threatDetector.TargetLost -= HandleTargetLost;
    }

    private void HandleTargetAcquired(IDamageable target)
    {
        _cyclicAttackBehaviour.SetTarget(target);

        if (_currentBehaviour is NonCyclicAttackBehaviour)
            return;

        SignalPopUpManager.RequestThreatPopup(transform.position, transform, new Vector3(0f, 0.4f, 0f));
        if (target is Component comp)
            ProjectileManager.RequestArrow(transform.position, comp.transform);
        SetActiveBehavior(_cyclicAttackBehaviour);
    }
    private void HandleTargetLost()
    {
        SetActiveBehavior(_idleBehaviour);
        
    }

    private void HandleCyclicAttackCompleted()
    {
        if (_threatDetector.CurrentTarget == null)
            SetActiveBehavior(_idleBehaviour);
    }



    protected override void HandleIdleCompleted()
    {
        if (_threatDetector.CurrentTarget != null)
            SetActiveBehavior(_cyclicAttackBehaviour);
    }


    protected override void SetActiveBehavior(IBehaviour behaviour)
    {
        if (behaviour == null || behaviour == _currentBehaviour)
            return;
        base.SetActiveBehavior(behaviour);

        switch (behaviour)
        {
            case IdleBehaviour:
                Debug.Log("Notifying Idle");
                NotifyBehaviorStateChanged(ArcherSate.Idle);
                break;

            case CyclicAttackBehaviour:
                Debug.Log("Notifying Attacking");
                NotifyBehaviorStateChanged(ArcherSate.Attacking);
                break;
        }
    }
}
