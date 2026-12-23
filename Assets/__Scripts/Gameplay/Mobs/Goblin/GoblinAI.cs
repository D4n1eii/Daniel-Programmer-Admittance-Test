using PixelRPG.Gameplay.Mobs;
using PixelRPG.Gameplay.Mobs.Sheep;
using PixelRPG.Gameplay.Mobs.Sheep.AI;
using PixelRPG.Gameplay.Player;
using Unity.VisualScripting;
using UnityEngine;
using GoblinState = MobStates.Goblin;

public class GoblinAI : GenericMobAI<MobStates.Goblin>
{
    private WanderBehaviour _wanderingBehaviour;
    private IdleBehaviour _idleBehaviour;

    protected override void Start()
    {
        SetActiveBehavior(_idleBehaviour);
    }
    protected override void Awake()
    {
        base.Awake();

        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _idleBehaviour = GetBehaviour<IdleBehaviour>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _idleBehaviour.IdleCompleted += HandleIdleCompleted;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _idleBehaviour.IdleCompleted -= HandleIdleCompleted;
    }
    private void HandleWanderCompleted()
    {
        SetActiveBehavior(_idleBehaviour);
    }

    protected override void HandleIdleCompleted()
    {
        SetActiveBehavior(_wanderingBehaviour);
    }


    protected override void SetActiveBehavior(IBehaviour target)
    {
        base.SetActiveBehavior(target);

        switch (target)
        {
            case WanderBehaviour:
                NotifyBehaviorStateChanged(GoblinState.Wandering);
                break;

            case IdleBehaviour:
                NotifyBehaviorStateChanged(GoblinState.Idle);
                break;
        }
    }
}