using PixelRPG.Animation;
using UnityEngine;

public class GoldDropAnimationController : ObjectAnimationController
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
        
        _animator.SetTrigger(AnimatorHashes.GoldDrop.Transition);

        _timer.StartTimer(Random.Range(4, 9));
    }

}
