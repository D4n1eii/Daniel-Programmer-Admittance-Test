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

        if (_collider is BoxCollider2D box)
        {
            box.size = new Vector2(_size, _size);
        }
    }
    #endregion


}
