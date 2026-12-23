using System;
using UnityEngine;

namespace PixelRPG.Animation.Mobs
{
    public abstract class GenericMobAnimationController<TAI, TState> : ObjectAnimationController
        where TAI : GenericMobAI<TState>
        where TState : struct, Enum
    {
        [SerializeField] protected TAI _mobAI;

        protected override void Awake()
        {
            base.Awake();
        }

        protected virtual void OnEnable()
        {
            if (_mobAI == null)
            {
                Debug.LogWarning($"[{name}] _mobAI ({typeof(TAI).Name}) is null on {transform.root.name}", this);
                return;
            }

            _mobAI.BehaviorStateChanged += HandleBehaviorStateChanged;
        }

        protected virtual void OnDisable()
        {
            if (_mobAI != null)
                _mobAI.BehaviorStateChanged -= HandleBehaviorStateChanged;
        }

        protected abstract void HandleBehaviorStateChanged(TState state);
    }
}
