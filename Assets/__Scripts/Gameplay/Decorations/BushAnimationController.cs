using UnityEngine;

public class BushAnimationController : ObjectAnimationController
{

    protected DetectionRangeBox _agroRange;

    [SerializeField] AgroRangeSpawner _agroRangeSpawner;

    private bool _hasTargets;
    protected override void Awake()
    {
        base.Awake();
        

        _timer.StartTimer(Random.Range(1, 3));
        HandleEventSubscription();
    }


    private void OnEnable()
    {
        _timer.TimerEnd += OnTimerEnd;

        if (_agroRangeSpawner == null)
            return;

        _agroRangeSpawner.RangeSpawned += HandleEventSubscription;

    }

    private void HandleEventSubscription()
    {
        if (_agroRange == null)
            _agroRange = _agroRangeSpawner != null ? _agroRangeSpawner.GetComponentInChildren<DetectionRangeBox>() : null;

        if (_agroRange == null)
        {
            Debug.LogWarning($"Missing AgroRange on {transform.root.name}", this);
            return;
        }

        _agroRange.TargetEntered -= OnTargetEntered;
        _agroRange.TargetExited -= OnTargetExited;

        _agroRange.TargetEntered += OnTargetEntered;
        _agroRange.TargetExited += OnTargetExited;
    }

    private void OnDisable()
    {
        if (_timer != null)
            _timer.TimerEnd -= OnTimerEnd;

        if (_agroRangeSpawner != null)
            _agroRangeSpawner.RangeSpawned -= HandleEventSubscription;

        if (_agroRange != null)
        {
            _agroRange.TargetEntered -= OnTargetEntered;
            _agroRange.TargetExited -= OnTargetExited;
        }
    }



    private void OnTargetEntered(Collider2D other)
    {

        Transform root = other.transform.root;
        if (root == null)
            return;

        Entity entity = root.GetComponent<Entity>();
        if (entity == null)
            return;

        BoxCollider2D rootCollider = root.GetComponent<BoxCollider2D>();
        if (rootCollider == null || other != rootCollider)
            return;

        _hasTargets = true;
        _animator.SetBool("HasTargets", true);

    }

    private void OnTargetExited(Collider2D other)
    {
        var targets = _agroRange.GetTargets<Entity>();
        _hasTargets = targets.Length > 0;
        _animator.SetBool("HasTargets", _hasTargets);
    }



    private void OnTimerEnd()
    {

        _animator.SetTrigger("Blow");

        _timer.StartTimer(Random.Range(4, 9));
    }
}
