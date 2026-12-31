using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;

public class NonCyclicAttackBehaviour : AttackBehaviourBase
{
    public event Action AttackCompleted;

    public bool IsAttackBusy => _attack != null && _attack.IsBusy;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void SetActive(bool active)
    {
        base.SetActive(active);

        if (!active)
        {
            if (_attack != null)
                _attack.AttackEnded -= HandleAttackEnded;

            return;
        }

        if (_attack == null || _attack.IsBusy)
            return;

        _attack.AttackEnded -= HandleAttackEnded;
        _attack.AttackEnded += HandleAttackEnded;
        _attack.Attack();
    }

  
    private void HandleAttackEnded()
    {
        if (_attack != null)
        {
            _attack.AttackEnded -= HandleAttackEnded;
        }
        AttackCompleted?.Invoke();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (_attack != null)
            _attack.AttackEnded -= HandleAttackEnded;
    }
}
