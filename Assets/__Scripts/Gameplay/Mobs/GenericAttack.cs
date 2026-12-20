using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Player.Tool;
using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class GenericAttack : MonoBehaviour
{
    public event Action AttackStarted;
    public event Action AttackEnded;

    protected Timer _attackCooldown;

    protected bool _canAttack = true;

    protected RangeContainer _attackRange;

    public bool IsBusy => !_canAttack;


    protected void Awake()
    {
        _attackCooldown = GetComponent<Timer>();
    }

    protected virtual void Start()
    {
        GameObject root = transform.root.gameObject;
        _attackRange = root.GetComponentInChildren<RangeContainer>(true);
        if (_attackRange == null)
            Debug.LogError("Range is null");
    }

    private void OnEnable()
    {
        _attackCooldown.TimerEnd += OnAttackCooldown;
    }
    private void OnDisable()
    {
        _attackCooldown.TimerEnd -= OnAttackCooldown;
    }

    private void OnAttackCooldown()
    {
        _canAttack = true;
        AttackEnded?.Invoke();
    }

    protected abstract void Attack();
    
}
