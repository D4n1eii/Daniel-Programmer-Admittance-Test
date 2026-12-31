using PixelRPG.Gameplay.Mobs;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public enum AttackTargetMode
{
    Single,
    Multiple
}

[RequireComponent(typeof(Timer))]
public abstract class AttackBase<TRange> : MonoBehaviour , IAttack where TRange : RangeContainer 
{

    [SerializeField] protected float _damage = 10;

    [SerializeField] protected LayerMask _damageableLayers;

    [SerializeField] private AttackTargetMode _targetMode;

    public event Action AttackStarted;
    public event Action AttackEnded;

    protected Timer _attackCooldownTimer;

    protected bool _canAttack = true;

    protected TRange _attackRange;

    public virtual bool IsBusy => !_canAttack;

    private Faction _attackerFaction;

    private IFactionProvider _targetFactionProvider;

    private TargetSelector _selector;


    protected virtual void Awake()
    {
        _attackCooldownTimer = GetComponent<Timer>();
        _targetFactionProvider = GetComponentInParent<IFactionProvider>();
        _attackerFaction = _targetFactionProvider.Faction;
        _selector = new TargetSelector();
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
        IDamageable[] allCandidates = _attackRange.GetTargets<IDamageable>(_damageableLayers);

        List<IDamageable> selected = _selector.SelectTargets(allCandidates, _attackerFaction);

        foreach (IDamageable target in selected)
        {
            DealDamageToTarget(target);
        }     
    }

    public virtual void Attack(IDamageable target)
    {
        if (!_canAttack) return;
        if (_selector.IsValidTarget(target, _attackerFaction) && HasTargetInRange(target))
        {
            _canAttack = false;
            _attackCooldownTimer.StartTimer(PlayerStats.AttackCooldown);
            AttackStarted?.Invoke();
            DealDamageToTarget(target);
        }
    }


    public void DealDamageToTarget(IDamageable target)
    {
        if (target == null) return;

        Component component = target as Component;

        Vector2 direction = component != null
            ? ((Vector2)(component.transform.position - transform.position)).normalized
            : Vector2.zero;

        target.TakeDamage(_damage, direction);

        TextPopUpManager.RequestDamagePopUp(component.transform.position, _damage);
    }
    

    public bool HasTargetInRange(IDamageable candidate)
    {
        if (candidate== null || _attackRange == null)
        {
            Debug.LogWarning($"CandidateNull={candidate == null} || AttackRangeNull={_attackRange == null}");
            return false;
        }
        return _attackRange.GetTargets<IDamageable>(_damageableLayers).Contains<IDamageable>(candidate);
    }
}
