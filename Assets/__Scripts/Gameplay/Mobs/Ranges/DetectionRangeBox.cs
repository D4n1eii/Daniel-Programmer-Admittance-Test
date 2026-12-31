using PixelRPG.Gameplay.Mobs;
using System;
using UnityEngine;

public class DetectionRangeBox : RangeContainer
{
    public event Action<Collider2D> TargetEntered;
    public event Action<Collider2D> TargetExited;
    #region Messages
    protected override void Start()
    {
        base.Start();
        if (_collider != null)
        {
            _collider.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.root == transform.root)
            return;

        TargetEntered?.Invoke(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.transform.root == transform.root)
            return;

        TargetExited?.Invoke(other);
    }

    #endregion
}
