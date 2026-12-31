using UnityEngine;

public class TargetSpriteFlipper : SpriteFacingController
{
    [SerializeField] private ThreatDetector _threatDetector;
    protected override void OnEnable()
    {
        _threatDetector.TargetAcquired += HandleTargetAcquired;
        _threatDetector.TargetLost += HandleTargetLost;
    }

    protected override void OnDisable()
    {
        _threatDetector.TargetAcquired -= HandleTargetAcquired;
        _threatDetector.TargetLost -= HandleTargetLost;
    }

    protected void HandleTargetAcquired(IDamageable target)
    {
        if (target is Component comp)
        {
            float direction = Vector2.Distance(transform.position, comp.transform.position);
            FaceDirection(direction);
        }
    }

    protected void HandleTargetLost()
    {
        FaceDirection(1f);
    }

}
