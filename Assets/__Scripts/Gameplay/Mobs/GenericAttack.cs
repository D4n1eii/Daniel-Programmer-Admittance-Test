using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Player.Tool;
using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public abstract class GenericAttack<TRange> : MonoBehaviour where TRange : RangeContainer
{

    [SerializeField] protected LayerMask _damageableLayers;

    public event Action AttackStarted;
    public event Action AttackEnded;

    protected Timer _attackCooldown;

    protected bool _canAttack = true;

    protected TRange _attackRange;

    public bool IsBusy => !_canAttack;



    protected virtual void Awake()
    {
        _attackCooldown = GetComponent<Timer>();
        

    }

    protected virtual void Start()
    {
        _attackRange = transform.root.GetComponentInChildren<TRange>(true);

    }

    protected virtual void OnEnable()
    {
        _attackCooldown.TimerEnd += OnAttackCooldown;
    }
    protected virtual void OnDisable()
    {
        _attackCooldown.TimerEnd -= OnAttackCooldown;
    }

    protected virtual void OnAttackCooldown()
    {
        _canAttack = true;
        AttackEnded?.Invoke();
    }



    public virtual void Attack()
    {
        if (!_canAttack) return;
        _attackCooldown.StartTimer(PlayerStats.AttackCooldown);
        _canAttack = false;
        AttackStarted?.Invoke();

        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
        IDamageable[] targets = _attackRange.GetTargets<IDamageable>(_damageableLayers);

        for (int i = 0; i < targets.Length; i++)
        {
            IDamageable target = targets[i];
            if (target == null || !alreadyHit.Add(target)) continue;

            Vector2 direction = target is Component comp
                ? ((Vector2)(comp.transform.position - transform.position)).normalized
                : Vector2.zero;

            target.TakeDamage(PlayerStats.AttackDamage, direction);
        }
    }

}
