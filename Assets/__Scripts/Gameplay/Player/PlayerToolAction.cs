using PixelRPG.Gameplay.Player.Tool;
using PixelRPG.UI.Mobs.Healthbar;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerToolAction : MonoBehaviour
{
    private Timer _toolCooldown;

    private PlayerToolSelector _toolSelector;

    [SerializeField] private PlayerToolBehaviour[] _toolBehaviours;

    private bool _canUseTool = true;

    public bool IsBusy => !_canUseTool;

    public event Action ToolUseStarted;
    public event Action ToolUseEnded;

    private void Awake()
    {
        _toolCooldown = GetComponent<Timer>();
        _toolSelector = GetComponent<PlayerToolSelector>();
    }

    private void OnEnable()
    {
        _toolCooldown.TimerEnd += OnToolCooldownEnd;
    }

    private void OnDisable()
    {
        _toolCooldown.TimerEnd -= OnToolCooldownEnd;
    }

    public void UseTool(InputAction.CallbackContext context)
    {
        if (!context.performed || !_canUseTool) return;

        PlayerToolBehaviour behaviour = Array.Find(
            _toolBehaviours,
            tool => tool.ToolType == _toolSelector.EquippedTool
        );


        if (behaviour == null) return;

        Debug.Log(_toolSelector.EquippedTool.ToString());
        _canUseTool = false;
        Debug.Log(behaviour.name);
        ToolUseStarted?.Invoke();

        behaviour.Use();

        Debug.Log("USED!");
        _toolCooldown.StartTimer(PlayerStats.AttackCooldown);
    }

    private void OnToolCooldownEnd()
    {
        _canUseTool = true;
        ToolUseEnded?.Invoke();
    }
}