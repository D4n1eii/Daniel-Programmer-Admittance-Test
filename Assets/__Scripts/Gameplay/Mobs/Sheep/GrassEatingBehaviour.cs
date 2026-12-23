using System;
using UnityEngine;

public class GrassEatingBehaviour : AIBehaviour
{
    public event Action GrassEatingCompleted;

    [SerializeField] private float _grassEatingTime = 4f;

    public override void SetActive(bool active)
    {
        base.SetActive(active);

        if (!active)
            return;

        if (_timer != null)
            _timer.StartTimer(_grassEatingTime);
    }

    protected override void OnTimerEnd()
    {
        GrassEatingCompleted?.Invoke();
    }
}