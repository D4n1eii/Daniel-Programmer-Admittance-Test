using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using GoblinState = MobStates.Goblin;

[RequireComponent(typeof(Timer))]
public class GoblinAI : BaseEntityAI<MobStates.Goblin>
{
    private WanderBehaviour _wanderingBehaviour;
    private StandIdleBehaviour _standIdleBehaviour;
    private NonCyclicAttackBehaviour _attackBehaviour;
    private PersecuteBehaviour _persecuteBehaviour;
    private ThreatDetector _threatDetector;

    protected override void Start()
    {
        base.Start();
        SetActiveBehavior(_standIdleBehaviour);

    }
    protected override void Awake()
    {
        base.Awake();
        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _standIdleBehaviour = GetBehaviour<StandIdleBehaviour>();
        _attackBehaviour = GetBehaviour<NonCyclicAttackBehaviour>();
        _persecuteBehaviour = GetBehaviour<PersecuteBehaviour>();
        _threatDetector = GetComponent<ThreatDetector>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _standIdleBehaviour.IdleCompleted += HandleIdleCompleted;
        _attackBehaviour.AttackCompleted += HandleAttackCompleted;
        _threatDetector.TargetAcquired += HandleTargetAcquired;
        _threatDetector.TargetLost += HandleTargetLost;
        _persecuteBehaviour.ReachedTarget += HandleReachedTarget;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _standIdleBehaviour.IdleCompleted -= HandleIdleCompleted;
        _attackBehaviour.AttackCompleted -= HandleAttackCompleted;
        _threatDetector.TargetAcquired -= HandleTargetAcquired;
        _threatDetector.TargetLost -= HandleTargetLost;
        _persecuteBehaviour.ReachedTarget -= HandleReachedTarget;

    }

    private void HandleTargetAcquired(IDamageable target)
    {
        _persecuteBehaviour.SetTarget(target);
        _attackBehaviour.SetTarget(target);

        if (_currentBehaviour is NonCyclicAttackBehaviour)
            return;

        SignalPopUpManager.RequestThreatPopup(transform.position, transform, new Vector3(0f, 0.4f, 0f));

        SetActiveBehavior(_persecuteBehaviour);
    }
    private void HandleTargetLost()
    {
        if (_currentBehaviour is NonCyclicAttackBehaviour)
            return;
        SetActiveBehavior(_wanderingBehaviour);
    }
    private void HandleWanderCompleted()
    {
        if (_threatDetector.CurrentTarget != null)
            SetActiveBehavior(_persecuteBehaviour);
        else
            SetActiveBehavior(_standIdleBehaviour);
    }

    private void HandleAttackCompleted()
    {
        IDamageable target = _threatDetector.CurrentTarget;

        if (target != null)
        {
            _persecuteBehaviour.SetTarget(target);
            SetActiveBehavior(_persecuteBehaviour);
        }
        else
        {
            SetActiveBehavior(_wanderingBehaviour);
        }
    }

    private void HandleReachedTarget()
    {
        SetActiveBehavior(_attackBehaviour);
    }


    protected override void HandleIdleCompleted()
    {
        if (_threatDetector.CurrentTarget != null)
            SetActiveBehavior(_persecuteBehaviour);
        else
            SetActiveBehavior(_wanderingBehaviour);
    }


    protected override void SetActiveBehavior(IBehaviour behaviour)
    {
        if (behaviour == null || behaviour == _currentBehaviour)
            return;
        base.SetActiveBehavior(behaviour);

        switch (behaviour)
        {
            case WanderBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Wandering);
                break;

            case StandIdleBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.StandIdle);

                break;

            case NonCyclicAttackBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Attacking);
                break;

            case PersecuteBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Persecuting);
                break;

        }
    }
}