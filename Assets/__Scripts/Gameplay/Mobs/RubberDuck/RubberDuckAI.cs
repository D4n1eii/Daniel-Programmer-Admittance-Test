using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
using RubberDuckState = MobStates.RubberDuck;
public class RubberDuckAI : GenericMobAI<RubberDuckState>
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
                NotifyBehaviorStateChanged(RubberDuckState.Wandering);
                break;

            case IdleBehaviour:
                NotifyBehaviorStateChanged(RubberDuckState.Idle);
                break;
        }
    }
}
