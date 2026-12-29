using System;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public class ThreatDetector : MonoBehaviour
{
    public event Action<IDamageable> TargetAcquired;
    public event Action TargetLost;

    private AgroRange _agroRange;
    [SerializeField] private float _lookInterval = 0.25f;

    private IDamageable _currentTarget;
    private Timer _timer;

    public IDamageable CurrentTarget => _currentTarget;

    private bool _looking;

    private void Awake()
    {
        _timer = GetComponent<Timer>();
    }

    private void Start()
    {
        _timer.StartTimer(_lookInterval);
        _agroRange = transform.root.GetComponentInChildren<AgroRange>();
    }

    private void OnEnable()
    {
        _timer.TimerEnd += HandleTimerEnd;
    }

    private void OnDisable()
    {
        _timer.TimerEnd -= HandleTimerEnd;
    }

    private void HandleTimerEnd()
    {
        _looking = true;
    }

    private void Update()
    {
        if (!_looking) return;

        _looking = false;

        IDamageable newTarget = FindClosestTarget();

        if (newTarget != _currentTarget)
        {
            if (newTarget != null)
            {
                _currentTarget = newTarget;
                
                TargetAcquired?.Invoke(_currentTarget);
       
                SignalPopUpManager.RequestThreatPopup(transform.position,transform,new Vector3(0f, 0.3f, 0f)
);
            }
            else
            {

                _currentTarget = null;
                TargetLost?.Invoke();
            }
        }

        _timer.StartTimer(_lookInterval);
    }

    private IDamageable FindClosestTarget()
    {
        IDamageable[] targets = _agroRange.GetTargets<IDamageable>();

        Vector2 currentPosition = transform.root.position;

        IDamageable closestTarget = null;
        float minimumDistance = float.MaxValue;

        foreach (IDamageable target in targets)
        {
            if (target is not Component comp)
                continue;

            float distance = Vector2.Distance(comp.transform.position, currentPosition);

            if (distance < minimumDistance)
            {
                minimumDistance = distance;
                closestTarget = target;
            }
        }
        return closestTarget;
    }

}
