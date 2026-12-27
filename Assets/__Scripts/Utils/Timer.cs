
using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float _remainingTime;
    public bool _isRunning;
    public event Action TimerEnd;
    public event Action TimerStarted;

    public void StartTimer(float duration)
    {
        _remainingTime = duration;
        _isRunning = true;
    }

    private void Update()
    {
        if (!_isRunning)
            return;
        TimerStarted?.Invoke();
        _remainingTime -= Time.deltaTime;

        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            _isRunning = false;
            TimerEnd?.Invoke();
        }
    }

    public void StopTimer()
    {
        _isRunning = false;
        _remainingTime = 0f;
    }
}
