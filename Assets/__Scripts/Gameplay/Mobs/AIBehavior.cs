using UnityEngine;

[RequireComponent(typeof(Timer))]
public abstract class AIBehaviour : MonoBehaviour, IBehaviour
{
    protected Timer _timer;

    protected virtual void Awake()
    {
        _timer = GetComponent<Timer>();
    }

    protected virtual void OnEnable()
    {
        _timer.TimerEnd += OnTimerEnd;
    }

    protected virtual void OnDisable()  
    {
        _timer.TimerEnd -= OnTimerEnd;
    }

    protected abstract void OnTimerEnd();

    public virtual void SetActive(bool active)
    {
        enabled = active;

        if (!active)
            if (_timer != null)
                _timer.StopTimer();
    }

}