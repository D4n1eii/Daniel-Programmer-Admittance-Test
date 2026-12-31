using System;
using UnityEngine;

public class CyclicAttackBehaviour : AttackBehaviourBase
{
    public event Action AttackCycleCompleted;

    public bool _isCycling = false;


    protected override void Awake()
    {
        base.Awake();
    }


    protected override void OnEnable()
    {
        base.OnEnable();
        _attack.AttackEnded += HandleAttackEnded;

    }
    public override void SetActive(bool active)
    {
        if (active)
        {
            _isCycling = true;
            StartAttackCycle();
        }
        else
        {
            _isCycling = false;
        }
    }


    private void HandleAttackEnded()
    {
        if (_target != null) {
            if (_attack.HasTargetInRange(_target) && _isCycling)
            {
                StartAttackCycle();
            }
            else
            {
                AttackCycleCompleted?.Invoke();
            }
        }
    }
        

    private void StartAttackCycle()
    {
        if (enabled && _attack.HasTargetInRange(_target) && !_attack.IsBusy) _attack.Attack(_target);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _attack.AttackEnded -= HandleAttackEnded;
    }
}
