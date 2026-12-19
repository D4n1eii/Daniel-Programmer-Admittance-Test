using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.U2D;

namespace PixelRPG.Gameplay.Mobs
{
    public class DynamicCollisionBoxAssessor : MonoBehaviour
    {

 

        #region Private Fields
        private DynamicCollisionBox _dynamicCollisionBox;
        private SpriteRenderer _spriteRenderer;

        #endregion


        #region Messages
        private void Awake()
        {
            _dynamicCollisionBox = GetComponent<DynamicCollisionBox>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void OnEnable()
        {
            _dynamicCollisionBox.RangeSet += AdjustColliderSize;
        }

        private void OnDisable()
        {
            _dynamicCollisionBox.RangeSet -= AdjustColliderSize;
        }
        #endregion


        #region Event Methods
        private void AdjustColliderSize(Collider2D collider)
        {
            if (_spriteRenderer == null || _spriteRenderer.sprite == null || collider == null)
            {
                return;
            }
            Bounds bounds = _spriteRenderer.sprite.bounds;
            
            Vector2 size = bounds.size;
            collider.offset = bounds.center;
            if (collider is CircleCollider2D circle)
            {
                circle.radius = Mathf.Max(bounds.extents.x, bounds.extents.y);
            }
            if (collider is BoxCollider2D box)
            {
                box.size = Vector2.one * size;
            }
            if (collider is PolygonCollider2D polygon) 
            {
                polygon.pathCount = _spriteRenderer.sprite.GetPhysicsShapeCount();

                for (int i = 0; i < polygon.pathCount; i++)
                {
                    List<Vector2> points = new List<Vector2>();
                    _spriteRenderer.sprite.GetPhysicsShape(i, points);

                    polygon.SetPath(i, points);
                }
            }
        }
        #endregion
    }
}