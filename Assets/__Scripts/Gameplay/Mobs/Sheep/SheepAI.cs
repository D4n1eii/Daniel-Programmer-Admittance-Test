using PixelRPG.Gameplay.Mobs.Sheep.AI;
using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using System;
using System.Collections.Generic;
using UnityEngine;
using SheepState = MobStates.Sheep;


public class SheepAI : GenericMobAI<MobStates.Sheep>
{
    private WanderBehaviour _wanderingBehaviour;
    private IdleBehaviour _idleBehaviour;
    private GrassEatingBehaviour _grassEatingBehaviour;

    private int _wanderCount;

    protected override void Start()
    {
        SetActiveBehavior(_idleBehaviour);
    }
    protected override void Awake()
    {
        base.Awake();

        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _idleBehaviour = GetBehaviour<IdleBehaviour>();
        _grassEatingBehaviour = GetBehaviour<GrassEatingBehaviour>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _idleBehaviour.IdleCompleted += HandleIdleCompleted;
        _grassEatingBehaviour.GrassEatingCompleted += HandleGrassEatingCompleted;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _idleBehaviour.IdleCompleted -= HandleIdleCompleted;
        _grassEatingBehaviour.GrassEatingCompleted -= HandleGrassEatingCompleted;

    }
    private void HandleWanderCompleted()
    {
        SetActiveBehavior(_idleBehaviour);
    }

    protected override void HandleIdleCompleted()
    {
        _wanderCount++;

        if (_wanderCount >= 3)
        {
            SetActiveBehavior(_grassEatingBehaviour);
            _wanderCount = 0;
            return;
        }

        SetActiveBehavior(_wanderingBehaviour);
    }

    private void HandleGrassEatingCompleted()
    {
        SetActiveBehavior(_wanderingBehaviour);
    }


    protected override void SetActiveBehavior(IBehaviour target)
    {
        base.SetActiveBehavior(target);

        switch (target)
        {
            case WanderBehaviour:
                NotifyBehaviorStateChanged(SheepState.Wandering);
                break;

            case IdleBehaviour:
                NotifyBehaviorStateChanged(SheepState.Idle);
                break;

            case GrassEatingBehaviour:
                NotifyBehaviorStateChanged(SheepState.EatingGrass);
                break;
        }
    }

}
