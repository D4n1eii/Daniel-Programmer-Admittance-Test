using UnityEngine;
namespace PixelRPG.Animation.Mobs.Sheep
{

    public class MonkAnimationController : MoveableObjectAnimationController
    {

        private MonkAI _monkAI;

        protected override void Awake()
        {
            base.Awake();
            _monkAI = transform.parent.GetComponent<MonkAI>();
        }


    }

}