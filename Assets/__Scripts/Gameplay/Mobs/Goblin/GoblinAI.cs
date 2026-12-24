using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using GoblinState = MobStates.Goblin;

[RequireComponent(typeof(Timer))]
public class GoblinAI : GenericMobAI<MobStates.Goblin>
{
    private WanderBehaviour _wanderingBehaviour;
    private IdleBehaviour _idleBehaviour;
    private AttackBehaviour _attackBehaviour;

    [SerializeField] private float _detectionInterval = 0.25f;
    private Timer _detectionTimer;
    private bool _isDetectionReady = true;

    protected override void Start()
    {
        base.Start();
        SetActiveBehavior(_idleBehaviour);

    }
    protected override void Awake()
    {
        _detectionTimer = GetComponent<Timer>();
        base.Awake();
        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _idleBehaviour = GetBehaviour<IdleBehaviour>();
        _attackBehaviour = GetBehaviour<AttackBehaviour>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _idleBehaviour.IdleCompleted += HandleIdleCompleted;
        _attackBehaviour.AttackCompleted += HandleAttackCompleted;

        _isDetectionReady = true;

        if (_detectionTimer != null)
        {
            _detectionTimer.TimerEnd += HandleDetectionTimerEnded; 
            _detectionTimer.StartTimer(_detectionInterval);
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _idleBehaviour.IdleCompleted -= HandleIdleCompleted;
        _attackBehaviour.AttackCompleted -= HandleAttackCompleted;
        if (_detectionTimer != null)
            _detectionTimer.TimerEnd -= HandleDetectionTimerEnded;


    }

    private void HandleDetectionTimerEnded()
    {
        _isDetectionReady = true;
    }

    private void Update()
    {
        if (!_isDetectionReady)
            return;

        _isDetectionReady = false;
        _detectionTimer?.StartTimer(_detectionInterval);

        if (_attackBehaviour == null)
            return;

        if (_currentBehaviour is AttackBehaviour)
            return;

        if (_attackBehaviour.IsAttackBusy)
            return;

        if (_attackBehaviour.HasTargetInRange())
        {

            SetActiveBehavior(_attackBehaviour);
        }
    }
    private void HandleWanderCompleted()
    {
        SetActiveBehavior(_idleBehaviour);
    }

    private void HandleAttackCompleted()
    {
        SetActiveBehavior(_idleBehaviour);
    }

    protected override void HandleIdleCompleted()
    {
        SetActiveBehavior(_wanderingBehaviour);
    }


    protected override void SetActiveBehavior(IBehaviour target)
    {
        if (target == null || target == _currentBehaviour)
            return;
        base.SetActiveBehavior(target);

        switch (target)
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

        }
    }
}