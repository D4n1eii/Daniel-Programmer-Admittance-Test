using System;
using UnityEngine;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    public class IdleBehaviour : AIBehaviour
    {
        public event Action IdleCompleted;
        public event Action IdleStarted;



        [SerializeField] private float _idleDuration = 2f;


        protected override void Awake()
        {
            base.Awake();
        }

        public override void SetActive(bool active)
        {
            base.SetActive(active);

            if (!active)
                return;
            IdleStarted?.Invoke();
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
