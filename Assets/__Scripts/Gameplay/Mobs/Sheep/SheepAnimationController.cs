using PixelRPG.Gameplay.Mobs.Sheep.AI;
using UnityEngine;
namespace PixelRPG.Animation.Mobs.Sheep
{

    public class SheepAnimationController : MoveableAnimationController
    {

        private SheepAI _sheepAI;

        protected override void Awake()
        {
            base.Awake();
            _sheepAI = GetComponent<SheepAI>();
            Debug.Log(_sheepAI);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _sheepAI.EatingGrass += PlayEatingGrassAnimation;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _sheepAI.EatingGrass -= PlayEatingGrassAnimation;
        }

        private void PlayEatingGrassAnimation(bool eatingGrass)
        {
            if (eatingGrass)
                _animator.SetBool(AnimatorHashes.Enemy.IsMoving, false);

            _animator.SetBool(AnimatorHashes.Enemy.IsEating, eatingGrass); 
        }
    }

}