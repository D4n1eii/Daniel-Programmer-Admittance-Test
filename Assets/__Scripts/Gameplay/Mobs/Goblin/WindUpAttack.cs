using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Movement;
using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using System;
using UnityEngine;

public class WindUpAttack<TRange> : AttackBase<TRange> where TRange : RangeContainer
{
    [SerializeField] private Timer _windupTimer;
    [SerializeField] private float _windUpDuration = 1f;

    [SerializeField] private EffectCoordinator _effectCoordinator;

    private bool _isWindingUp;


    public event Action WindupStarted;
    public event Action WindupCompleted;

    private IDamageable _intendedTarget;
    public override bool IsBusy => _isWindingUp || !_canAttack;
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        _windupTimer.TimerEnd += HandleWindUpCompleted;
        base.OnEnable();
    }
    protected override void OnDisable()
    {
        _windupTimer.TimerEnd -= HandleWindUpCompleted;
        _windupTimer.StopTimer();
        _isWindingUp = false;
        _intendedTarget = null;
        base.OnDisable();
    }

    protected override void OnAttackCooldown()
    {
        base.OnAttackCooldown();
    }

    public override void Attack()
    {

        if (!_canAttack || _isWindingUp)
            return;

        StartWindUp();
    }

    public override void Attack(IDamageable target)
    {
        if (!_canAttack || _isWindingUp)
            return;
        _intendedTarget = target;
        StartWindUp();
    }


    private void StartWindUp()
    {
        _isWindingUp = true;
        NotifyWindUpStarted();
        _effectCoordinator.RequestNonDirectionalEffect(EffectType.WindUpFlash);
        _windupTimer.StartTimer(_windUpDuration);

    }

    private void HandleWindUpCompleted()
    {
        if (_isWindingUp)
        {
            _isWindingUp = false;
            NotifyWindUpCompleted();
            if (_intendedTarget != null)
            {
                
                base.Attack(_intendedTarget);
                _intendedTarget = null;
            }
            else
            {
                base.Attack();
            }
           
        }
    }


    public void NotifyWindUpStarted()
    {
        WindupStarted?.Invoke();
    }

    public void NotifyWindUpCompleted()
    {
        WindupCompleted?.Invoke();
    }
}
