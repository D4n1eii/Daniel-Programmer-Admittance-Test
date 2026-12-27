using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using GoblinState = MobStates.Goblin;

[RequireComponent(typeof(Timer))]
public class GoblinAI : GenericMobAI<MobStates.Goblin>
{
    private WanderBehaviour _wanderingBehaviour;
    private IdleBehaviour _idleBehaviour;
    private AttackBehaviour _attackBehaviour;
    private PersecuteBehaviour _persecuteBehaviour;

    private ThreatDetector _threatDetector;

    protected override void Start()
    {
        base.Start();
        SetActiveBehavior(_idleBehaviour);

    }
    protected override void Awake()
    {
        base.Awake();
        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _idleBehaviour = GetBehaviour<IdleBehaviour>();
        _attackBehaviour = GetBehaviour<AttackBehaviour>();
        _persecuteBehaviour = GetBehaviour<PersecuteBehaviour>();
        _threatDetector = GetComponent<ThreatDetector>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _idleBehaviour.IdleCompleted += HandleIdleCompleted;
        _attackBehaviour.AttackCompleted += HandleAttackCompleted;
        _threatDetector.TargetAcquired += HandleTargetAcquired;
        _threatDetector.TargetLost += HandleTargetLost;
        
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _idleBehaviour.IdleCompleted -= HandleIdleCompleted;
        _attackBehaviour.AttackCompleted -= HandleAttackCompleted;
        _threatDetector.TargetAcquired -= HandleTargetAcquired;
        _threatDetector.TargetLost -= HandleTargetLost;
    }

    private void Update()
    {
        if (_currentBehaviour is AttackBehaviour)
            return;

        if (_attackBehaviour.HasTargetInRange() && !_attackBehaviour.IsAttackBusy)
            SetActiveBehavior(_attackBehaviour);
    }

    private void HandleTargetAcquired(IDamageable target)
    {
        _persecuteBehaviour.SetTarget(target);
        _attackBehaviour.SetTarget(target);

        if (_currentBehaviour is AttackBehaviour)
            return;

        SetActiveBehavior(_persecuteBehaviour);
    }
    private void HandleTargetLost()
    {
        if (_currentBehaviour is AttackBehaviour)
            return;

        SetActiveBehavior(_wanderingBehaviour);
    }
    private void HandleWanderCompleted()
    {
        if (_threatDetector.CurrentTarget != null)
            SetActiveBehavior(_persecuteBehaviour);
        else
            SetActiveBehavior(_idleBehaviour);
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

            case IdleBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Idle);

                break;

            case AttackBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Attacking);
                break;

            case PersecuteBehaviour:
                    NotifyBehaviorStateChanged(GoblinState.Persecuting);
                break;

        }
    }
}