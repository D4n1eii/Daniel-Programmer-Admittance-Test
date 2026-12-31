using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;



public class PersecuteBehaviour : AIBehaviour
{
    public event Action ReachedTarget;
    [SerializeField] private CharacterMovement _movement;
    private IDamageable _target;


    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    public void SetTarget(IDamageable target)
    {
        _target = target;
        
    }

    public override void SetActive(bool flag)
    {
        base.SetActive(flag);
        if (!flag)
            _movement.StopMoving();
        if (!flag || _target is not Component comp)
            return;

        Vector2 direction = (comp.transform.position - transform.root.position).normalized;

        _movement.SetMovement(direction);
    }

    private void FixedUpdate()
    {
        if (_target == null) return;
        if (_target is not Component comp) return;

        Vector2 direction = (comp.transform.position - transform.root.position);
        _movement.SetMovement(direction.normalized);
        if (direction.magnitude < 0.7f)
        {
            ReachedTarget?.Invoke();
        }
    }
}
