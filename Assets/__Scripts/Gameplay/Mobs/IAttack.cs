using System;
using UnityEngine;

public interface IAttack
{
    bool IsBusy { get; }
    event Action AttackStarted;
    event Action AttackEnded;
    void Attack();
    void Attack(IDamageable target);
    bool HasTargetInRange(IDamageable target);

}