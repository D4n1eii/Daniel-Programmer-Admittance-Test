using PixelRPG.Gameplay.Mobs.Sheep.AI;
using PixelRPG.Gameplay.Movement;
using UnityEngine;

public class StandIdleBehaviour : IdleBehaviour
{
    [SerializeField] private CharacterMovement _movement;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void SetActive(bool active)
    {

        if (active && _movement != null)
            _movement.StopMoving();

        base.SetActive(active);
    }
}
