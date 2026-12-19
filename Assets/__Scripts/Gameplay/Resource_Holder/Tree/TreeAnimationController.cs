using UnityEngine;

public class TreeAnimationController : ObjectAnimationController
{
    protected override void Awake()
    {
        base.Awake();
        _timer.StartTimer(Random.Range(1, 3));
    }
    private void OnEnable()
    {
        _timer.TimerEnd += OnTimerEnd;
    }

    private void OnDisable()
    {
        _timer.TimerEnd -= OnTimerEnd;
    }


    private void OnTimerEnd()
    {
        _animator.SetTrigger("Blow");

        _timer.StartTimer(Random.Range(4, 9));
    }
}
