using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;

public class AttackBehaviour : AIBehaviour
{
    public event Action AttackCompleted;


    [SerializeField] private CharacterMovement _movement;

    [SerializeField] private MonoBehaviour _attackSource;

    [SerializeField] private SpriteFlipper _spriteFlipper;

    private IAttack _attack;

    public bool IsAttackBusy => _attack != null && _attack.IsBusy;

    public bool HasTargetInRange() => _attack != null && _attack.HasTargetInRange();

    private IDamageable _target;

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
            if (_attack != null)
                _attack.AttackEnded -= HandleAttackEnded;

            return;
        }

        if (_attack == null || _attack.IsBusy)
            return;

        _attack.AttackEnded -= HandleAttackEnded;
        _attack.AttackEnded += HandleAttackEnded;
        _movement.StopMoving();
        FaceTarget();
        _attack.Attack();
    }

    public void SetTarget(IDamageable target)
    {
        _target = target;
    }
    private void FaceTarget()
    {
        if (_target is not Component targetComponent)
            return;

        float direction = targetComponent.transform.position.x - transform.root.position.x;

        _spriteFlipper.FaceDirection(direction);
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
    }
}
