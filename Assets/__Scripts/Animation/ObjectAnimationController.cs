using PixelRPG.Animation;
using PixelRPG.Gameplay.Movement;
using UnityEngine;
[RequireComponent(typeof(Animator))]

[RequireComponent(typeof(Timer))]
public class ObjectAnimationController : MonoBehaviour
{
    protected Timer _timer;
    protected Animator _animator;

    protected virtual void Awake()
    {
        _animator = GetComponent<Animator>();
        _timer = GetComponent<Timer>();
    }

}
