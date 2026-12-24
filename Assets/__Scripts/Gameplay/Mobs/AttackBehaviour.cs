using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;

public class AttackBehaviour : AIBehaviour
{
    public event Action AttackCompleted;


    [SerializeField] private CharacterMovement _movement;

    [SerializeField] private MonoBehaviour _attackSource;

    private IAttack _attack;

    public bool IsAttackBusy => _attack != null && _attack.IsBusy;

    private bool _hasAttackedThisActivation;

    public bool HasTargetInRange() => _attack != null && _attack.HasTargetInRange();

    protected override void Awake()
    {
        base.Awake();
        _attack = _attackSource as IAttack ?? GetComponent<IAttack>();
    }

    public override void SetActive(bool active)
    {
        base.SetActive(active);

        if (!active)
        {
            _attack.AttackEnded -= HandleAttackEnded;
            _hasAttackedThisActivation = false;
            return;
        }

        if (_attack == null || _hasAttackedThisActivation)
            return;

        _hasAttackedThisActivation = true;

        _attack.AttackEnded -= HandleAttackEnded;
        _attack.AttackEnded += HandleAttackEnded;

        _attack.Attack();
    }

    protected override void OnTimerEnd()
    {
        if (_attack == null)
        {
            Debug.LogWarning($"No {nameof(IAttack)} found on {name}.", this);
            return;
        }
        _attack.AttackEnded += HandleAttackEnded;
        _attack.Attack();

    }


    private void HandleAttackEnded()
    {
        if (_attack != null)
            _attack.AttackEnded -= HandleAttackEnded;

        AttackCompleted?.Invoke();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (_attack != null)
            _attack.AttackEnded -= HandleAttackEnded;
        _hasAttackedThisActivation = false;
    }
}
