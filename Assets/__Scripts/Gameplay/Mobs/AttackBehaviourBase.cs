using System;
using UnityEngine;

public class AttackBehaviourBase : AIBehaviour
{
    [SerializeField] protected MonoBehaviour _attackSource;

    protected IAttack _attack;

    protected bool HasTargetInRange() => _attack != null && _attack.HasTargetInRange(_target);

    protected IDamageable _target;

    protected override void Awake()
    {
        base.Awake();
        _attack = _attackSource as IAttack ?? GetComponent<IAttack>();
    }

    public void SetTarget(IDamageable target)
    {
        _target = target;
    }
}
