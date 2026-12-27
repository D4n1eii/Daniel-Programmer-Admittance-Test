using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Player.Tool;
using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public abstract class GenericAttack<TRange> : MonoBehaviour , IAttack where TRange : RangeContainer 
{

    [SerializeField] protected float _damage = 10;

    [SerializeField] protected LayerMask _damageableLayers;

    public event Action AttackStarted;
    public event Action AttackEnded;

    protected Timer _attackCooldownTimer;

    protected bool _canAttack = true;

    protected TRange _attackRange;

    public virtual bool IsBusy => !_canAttack;


    protected virtual void Awake()
    {
        _attackCooldownTimer = GetComponent<Timer>();
    }

    protected virtual void Start()
    {
        _attackRange = transform.root.GetComponentInChildren<TRange>(true);


    }

    protected virtual void OnEnable()
    {
        _attackCooldownTimer.TimerEnd += OnAttackCooldown;
    }
    protected virtual void OnDisable()
    {
        _attackCooldownTimer.TimerEnd -= OnAttackCooldown;
    }

    protected virtual void OnAttackCooldown()
    {
        _canAttack = true;

        AttackEnded?.Invoke();
    }



    public virtual void Attack()
    {

        if (!_canAttack) return;
        _canAttack = false;
        _attackCooldownTimer.StartTimer(PlayerStats.AttackCooldown);
        AttackStarted?.Invoke();



        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
        IDamageable[] targets = _attackRange.GetTargets<IDamageable>(_damageableLayers);

        for (int i = 0; i < targets.Length; i++)
        {
            IDamageable target = targets[i];
            if (target == null || !alreadyHit.Add(target)) continue;
            Component component = target as Component;
            Vector2 direction = component != null
               ? ((Vector2)(component.transform.position - transform.position)).normalized
               : Vector2.zero;
            target.TakeDamage(_damage, direction);
            PopUpManager.RequestPopUp(PopUpType.Damage, _damage, transform.position);
        }
    }

    public bool HasTargetInRange()
    {
        if (_attackRange == null)
            return false;

        IDamageable[] targets = _attackRange.GetTargets<IDamageable>(_damageableLayers);
        return targets != null && targets.Length > 0;
    }
}
