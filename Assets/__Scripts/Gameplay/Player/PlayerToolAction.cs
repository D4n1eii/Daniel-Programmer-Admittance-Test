using PixelRPG.Gameplay.Player.Tool;
using PixelRPG.UI.Mobs.Healthbar;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerToolRangeSpawner))]
public class PlayerToolAction : MonoBehaviour
{
    #region Private Fields
    private PlayerToolRangeSpawner _spawner;
    private int _equippedTool;
    private float _cooldownRemaining;



    private float _knifeCooldownRemaining;
    private float _busyRemaining;

    #region Constants
    private const int KnifeTool = 4;

    #endregion
    public event Action OnToolUsed;

    public event Action OnKnifeUsed;

    #endregion

    #region Properties
    public bool IsAttacking => _cooldownRemaining > PlayerStats.CooldownDuration - PlayerStats.AttackDuration;
    public bool IsBusy => _busyRemaining > 0f; 

    #endregion

    #region Events
    public event Action<bool> OnCooldown;
    #endregion

    #region Messages
    private void Awake()
    {
        _spawner = GetComponent<PlayerToolRangeSpawner>();
    }

    private void Update()
    {
        _knifeCooldownRemaining -= Time.deltaTime;
        _busyRemaining -= Time.deltaTime;
    }

    private void OnEnable()
    {
        PlayerToolSelector.OnToolEquip += HandleEquip;
        PlayerToolSelector.OnToolUnEquip += HandleUnEquip;
    }

    private void OnDisable()
    {
        PlayerToolSelector.OnToolEquip -= HandleEquip;
        PlayerToolSelector.OnToolUnEquip -= HandleUnEquip;
    }
    #endregion


    #region Public Methods
    public void UseTool(InputAction.CallbackContext context)
    {
        if (!context.performed || _equippedTool == 0) return;
        Act(_equippedTool);
    }
    #endregion

    #region Private Methods
    private void HandleEquip(int tool) => _equippedTool = tool;
    private void HandleUnEquip() => _equippedTool = 5;

    private void Act(int tool)
    {
        if (IsBusy) return;
        if (tool == KnifeTool && _knifeCooldownRemaining > 0f) return;

        _busyRemaining = PlayerStats.AttackDuration;
        OnToolUsed?.Invoke();

        if (tool == KnifeTool)
        {
            _knifeCooldownRemaining = PlayerStats.CooldownDuration;
            Attack();
        }
    }

    private void Attack()
    {
        HashSet<Health> alreadyHit = new HashSet<Health>();

        foreach (Collider2D target in _spawner.SpawnedRange.GetTargets())
        {
            if (target.isTrigger || target.transform.IsChildOf(transform)) continue;

            Health health = target.GetComponentInParent<Health>();
            if (health == null || !alreadyHit.Add(health)) continue;
            Vector2 offset = health.transform.position - transform.position;          
            Vector2 direction = offset.normalized;
            health.TakeDamage(PlayerStats.AttackDamage,direction);

        }
    }
    #endregion
}