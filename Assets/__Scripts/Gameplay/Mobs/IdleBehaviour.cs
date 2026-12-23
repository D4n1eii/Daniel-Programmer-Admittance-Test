using PixelRPG.Gameplay.Movement;
using System;
using UnityEngine;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    [RequireComponent(typeof(CharacterMovement))]
    public class IdleBehaviour : AIBehaviour
    {
        public event Action IdleCompleted;
        public event Action IdleStarted;



        [SerializeField] private float _idleDuration = 2f;

        private CharacterMovement _movement;

        protected override void Awake()
        {
            base.Awake();
            _movement = GetComponent<CharacterMovement>();
        }

        public override void SetActive(bool active)
        {
            base.SetActive(active);

            if (!active)
                return;

            IdleStarted?.Invoke();
            if (_movement != null)
                _movement.SetMovement(Vector2.zero);
            if (_timer != null)
                _timer.StartTimer(_idleDuration);
        }

        protected override void OnTimerEnd()
        {
            if (!enabled)
                return;

            IdleCompleted?.Invoke();
        }
    }
}
