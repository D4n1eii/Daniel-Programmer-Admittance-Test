using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using RubberDuckState = MobStates.RubberDuck;
public class RubberDuckAI : BaseEntityAI<RubberDuckState>
{
    private WanderBehaviour _wanderingBehaviour;
    private StandIdleBehaviour _standIdleBehaviour;


    protected override void Start()
    {
        SetActiveBehavior(_standIdleBehaviour);
    }
    protected override void Awake()
    {
        base.Awake();

        _wanderingBehaviour = GetBehaviour<WanderBehaviour>();
        _standIdleBehaviour = GetBehaviour<StandIdleBehaviour>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _wanderingBehaviour.WanderCompleted += HandleWanderCompleted;
        _standIdleBehaviour.IdleCompleted += HandleIdleCompleted;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _wanderingBehaviour.WanderCompleted -= HandleWanderCompleted;
        _standIdleBehaviour.IdleCompleted -= HandleIdleCompleted;

    }
    private void HandleWanderCompleted()
    {
        SetActiveBehavior(_standIdleBehaviour);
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
                NotifyBehaviorStateChanged(RubberDuckState.Wandering);
                break;

            case PixelRPG.Gameplay.Mobs.Sheep.AI.IdleBehaviour:
                NotifyBehaviorStateChanged(RubberDuckState.StandIdle);
                break;
        }
    }
}
