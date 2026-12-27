using PixelRPG.Gameplay.Mobs;
using UnityEngine;

public class AgroRange : RangeContainer
{
    #region Messages
    protected override void Start()
    {
        base.Start();
        if (_collider != null)
        {
            _collider.isTrigger = true;
        }
    }

    #endregion
}