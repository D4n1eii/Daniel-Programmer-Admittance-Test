using PixelRPG.Gameplay.Mobs;
using UnityEngine;

public class AgroRange : RangeContainer
{
    #region Private Fields
    private float _size = 2f;
    #endregion


    #region Properties
    public float Size { get; set; }
    #endregion

    #region Messages
    protected override void Start()
    {
        base.Start();
        if (_collider != null)
        {
            _collider.isTrigger = true;
            ApplySize();
        }
    }

    #endregion

    #region Private Methods
    private void ApplySize()
    {
        if (_collider is CircleCollider2D circle)
        {
            circle.radius = _size;
        }
    }
    #endregion


}
