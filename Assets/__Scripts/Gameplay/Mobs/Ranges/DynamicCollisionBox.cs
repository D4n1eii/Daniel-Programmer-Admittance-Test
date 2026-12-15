using System;
using UnityEngine;


namespace PixelRPG.Gameplay.Mobs
{


    [RequireComponent(typeof(DynamicCollisionBoxAssessor))]
    public class DynamicCollisionBox : RangeContainer
    {

        #region Messages
        protected override void Start()
        {
            base.Start();
            _collider.isTrigger = false;
        }
        #endregion
    }
}