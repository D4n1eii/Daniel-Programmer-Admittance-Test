using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Player;
using PixelRPG.Gameplay.Player.Tool;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public event Action AttackStarted;
    public event Action AttackEnded;

    private Timer _knifeCooldown;

    private bool _canAttack = true;

    private PlayerToolRange _playerToolRange;

    public bool IsBusy => !_canAttack;

    private PlayerToolSelector _toolSelector;


    private void Awake()
    {
        _knifeCooldown = GetComponent<Timer>();
        _toolSelector = GetComponentInParent<Player>().GetComponentInChildren<PlayerToolSelector>();
    }

    private void Start()
    {
        Player player = GetComponentInParent<Player>();
        _playerToolRange = player.GetComponentInChildren<PlayerToolRange>(true);
        if (_playerToolRange == null)
            Debug.LogError("PlayerAttack: PlayerToolRange is null!");
    }

    private void OnEnable()
    {
        _knifeCooldown.TimerEnd += OnKnifeCooldownEnd;
    }
    private void OnDisable()
    {
        _knifeCooldown.TimerEnd -= OnKnifeCooldownEnd;
    }

    private void OnKnifeCooldownEnd()
    {
        _canAttack = true;
        AttackEnded?.Invoke();
    }

    public void Attack()
    {

        if (!_canAttack) return;
        if (_toolSelector.EquippedTool != ToolType.Knife) return;
        if (!_canAttack) return;

        _canAttack = false;
        AttackStarted?.Invoke();
        _knifeCooldown.StartTimer(PlayerStats.AttackCooldown);


        HashSet<Health> alreadyHit = new HashSet<Health>();


        foreach (Mob target in _playerToolRange.GetTargets<Mob>())
        {
            if (target == null) continue;

            Health health = target.GetComponentInChildren<Health>();

            if (health == null)
            {
                health = target.transform.root.GetComponentInChildren<Health>();
            }

            if (health == null || !alreadyHit.Add(health)) continue;
            Vector2 offset = health.transform.position - transform.position;
            Vector2 direction = offset.normalized;
            health.TakeDamage(PlayerStats.AttackDamage, direction);
        }
    }

}
