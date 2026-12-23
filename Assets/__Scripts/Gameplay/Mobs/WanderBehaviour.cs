using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;
using URandom = UnityEngine.Random;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    public class WanderBehaviour : AIBehaviour
    {
        public event Action WanderCompleted;

        [SerializeField] private float _wanderDuration = 3f;

        [SerializeField] private CharacterMovement _movement;

        protected override void Awake()
        {
            base.Awake();
        }

        public override void SetActive(bool active)
        {
            base.SetActive(active);

            if (!active)
            {
                if (_movement != null)
                    _movement.SetMovement(Vector2.zero);
                return;
            }

            Vector2 direction = URandom.insideUnitCircle.normalized;
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;


            if (_movement != null)
                _movement.SetMovement(direction);
            if (_timer != null)
                _timer.StartTimer(_wanderDuration);
        }

        protected override void OnTimerEnd()
        {
            if (!enabled)
                return;

            if (_movement != null)
                _movement.SetMovement(Vector2.zero);
            WanderCompleted?.Invoke();
        }
    }
}
