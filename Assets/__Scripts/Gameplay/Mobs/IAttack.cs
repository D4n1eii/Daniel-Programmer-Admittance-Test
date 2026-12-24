using System;

public interface IAttack
{
    bool IsBusy { get; }
    event Action AttackStarted;
    event Action AttackEnded;
    void Attack();
    bool HasTargetInRange();
}