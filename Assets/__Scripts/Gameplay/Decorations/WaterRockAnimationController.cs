using PixelRPG.Animation;
using UnityEngine;

public class WaterRockAnimationController : ObjectAnimationController
{
    protected override void Awake()
    {
        base.Awake();
        _timer.StartTimer(Random.Range(1, 3));
    }


    private void OnEnable()
    {
        if (_timer != null)
            _timer.TimerEnd += OnTimerEnd;
    }



    private void OnDisable()
    {
        if (_timer != null)
            _timer.TimerEnd -= OnTimerEnd;
    }



    private void OnTimerEnd()
    {
        _animator.SetTrigger(AnimatorHashes.WaterRock.Buoy);

        _timer.StartTimer(Random.Range(4, 9));
    }
}
