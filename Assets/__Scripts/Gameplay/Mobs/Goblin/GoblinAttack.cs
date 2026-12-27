using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using System;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public class GoblinAttack : GenericAttack<GoblinAttackRange>
{

    [SerializeField] private Timer _windupTimer;
    [SerializeField] private float _windUpDuration = 1f;

    [SerializeField] private GoblinMovement _goblinMovement;

    [SerializeField] private EffectCoordinator _effectCoordinator;

    private bool _isWindingUp;


    public event Action WindupStarted;
    public event Action WindupCompleted;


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

        _isWindingUp = true;

        WindupStarted?.Invoke();

        _effectCoordinator.RequestNonDirectionalEffect(EffectType.WindUpFlash);
        _windupTimer.StartTimer(_windUpDuration);
    }


    private void HandleWindUpCompleted()
    {
        if (_isWindingUp)
        {
            _isWindingUp = false;
            WindupCompleted?.Invoke();
            base.Attack();
        }
    }
}
