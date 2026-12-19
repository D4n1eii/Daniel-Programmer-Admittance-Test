using System;
using UnityEngine;


namespace PixelRPG.Gameplay.Mobs {
    public enum Shape
    {
        Circle,
        Box,
        Capsule,
        Polygon
    }
    public abstract class RangeContainer : MonoBehaviour
    {
        #region Private Serializable Fields
        [SerializeField] protected Shape _shape = Shape.Circle;
        #endregion
        #region Protected Fields
        protected Collider2D _collider;
        #endregion

        protected float _size;

        public float Size => _size;


        public void SetSize(float size)
        {
            _size = size;
            ApplySize();
        }

        private void ApplySize()
        {
            if (_size > 0f && _collider is CircleCollider2D circle)
            {
                circle.radius = _size;
            }
        }



        #region Properties
        public Collider2D Collider2D => _collider;
        #endregion
        #region Events
        public event Action<Collider2D> RangeSet;
        #endregion

        #region Messages
        protected virtual void Start()
        {
            switch (_shape)
            {
                case Shape.Circle:
                    _collider = gameObject.AddComponent<CircleCollider2D>();
                    break;

                case Shape.Box:
                    _collider = gameObject.AddComponent<BoxCollider2D>();
                    break;

                case Shape.Capsule:
                    _collider = gameObject.AddComponent<CapsuleCollider2D>();
                    break;

                case Shape.Polygon:
                    _collider = gameObject.AddComponent<PolygonCollider2D>();
                    break;
            }
            _collider.isTrigger = false;
            ApplySize();
            RangeSet?.Invoke(_collider);
        }
        #endregion
    }
}