using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public class ThreatDetector : MonoBehaviour
{
    public event Action<IDamageable> TargetAcquired;
    public event Action TargetLost;

    private DetectionRangeBox _agroRange;
    [SerializeField] private float _lookInterval = 0.25f;

    private IDamageable _currentTarget;
    private Timer _timer;

    public IDamageable CurrentTarget => _currentTarget;

    private bool _looking;

    private IFactionProvider _selfFactionProvider;

    private Faction _thisFaction;

    private TargetSelector _targetSelector;
    private TargetPriorityEvaluator _evaluator;
    private void Awake()
    {
        _timer = GetComponent<Timer>();
        _selfFactionProvider = GetComponentInParent<IFactionProvider>();
        _thisFaction = _selfFactionProvider != null ? _selfFactionProvider.Faction : default;
        _targetSelector = new TargetSelector();
        _evaluator = new TargetPriorityEvaluator();
    }

    private void Start()
    {
        _timer.StartTimer(_lookInterval);
        _agroRange = transform.root.GetComponentInChildren<DetectionRangeBox>();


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
        List<IDamageable> filteredByHostility = _targetSelector.SelectTargets(targets, _thisFaction);
        IDamageable priority = _evaluator.GetTopPriorityTarget(filteredByHostility, transform.root.transform);
        return priority;
    }

}
