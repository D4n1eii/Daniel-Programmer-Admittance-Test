using PixelRPG.Gameplay.Mobs.Sheep.AI;
using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class GenericMobAI<TState> : MonoBehaviour where TState : struct, Enum
{
    protected readonly List<IBehaviour> _activeBehaviors = new();

    [SerializeField] protected AIBehaviour[] _behaviours;

    public TState CurrentState { get; protected set; }

    public event Action<TState> BehaviorStateChanged;


    protected IBehaviour _currentBehaviour;

    protected virtual void Start() { }

    protected virtual void Awake() { }

    protected virtual void OnEnable() { }

    protected virtual void OnDisable() { }
    
    protected virtual void HandleIdleCompleted() { }

    protected T GetBehaviour<T>() where T : AIBehaviour
    {
        foreach (AIBehaviour behaviour in _behaviours)
        {
            if (behaviour is T result)
                return result;
        }

        return null;
    }
    protected virtual void SetActiveBehavior(IBehaviour target)
    {
        if (_currentBehaviour == target)
            return;

        _currentBehaviour?.SetActive(false);
        _currentBehaviour = target;
        _currentBehaviour?.SetActive(true);
    }

    protected void NotifyBehaviorStateChanged(TState state)
    {
        if (EqualityComparer<TState>.Default.Equals(CurrentState, state))
            return;

        CurrentState = state;
        BehaviorStateChanged?.Invoke(state);
    }
}
