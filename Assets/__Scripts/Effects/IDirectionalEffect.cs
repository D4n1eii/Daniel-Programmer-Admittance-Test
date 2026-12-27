using UnityEngine;

public interface IDirectionalEffect : IEffectBase
{
    void Trigger(Vector2 direction);
}