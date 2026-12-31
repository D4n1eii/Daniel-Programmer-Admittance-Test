using System;
using System.Collections.Generic;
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
        #endregion
        #region Protected Fields
        protected Collider2D _collider;
        protected Shape _shape = Shape.Circle;

        [SerializeField] private LayerMask _targetLayers = Physics2D.AllLayers;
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

            if (_size > 0f && _collider is BoxCollider2D box)
            {
                box.size = new Vector2(_size, _size);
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

        public void SetShape(Shape shape)
        {
            _shape = shape;
        }
        #endregion

        public T[] GetTargets<T>(bool includeParents = true, bool includeChildren = true) where T : class
        {
            return GetTargets<T>(_targetLayers, includeParents, includeChildren);
        }

        public T[] GetTargets<T>(
             LayerMask layerMask,
             bool includeParents = true,
             bool includeChildren = true,
             bool ignoreTriggers = true) where T : class
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, Size, layerMask);

            var targets = new List<T>(colliders.Length);
            var seen = new HashSet<T>();
            Transform selfRoot = transform.root;


            for (int i = 0; i < colliders.Length; i++)
            {
                Collider2D col = colliders[i];

                if (col == null || col.transform.root == selfRoot)
                    continue;

                if (ignoreTriggers && col.isTrigger)
                    continue;

                T target = col.GetComponent<T>()
                           ?? (includeParents ? col.GetComponentInParent<T>() : null)
                           ?? (includeChildren ? col.GetComponentInChildren<T>(true) : null);

                if (target != null && seen.Add(target))
                {
                    targets.Add(target);
                }
            }


            return targets.ToArray();
        }
    }


}