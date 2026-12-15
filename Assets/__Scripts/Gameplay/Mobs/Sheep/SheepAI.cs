using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using UnityEngine;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    [RequireComponent(typeof(SheepMovement))]
    public class SheepAI : MonoBehaviour
    {
        #region Private Fields
        private SheepMovement _sheepMovement;

        private AgroRange _range;

        private Rigidbody2D _rigidBody2D;
        #endregion


        #region Messages
        private void Awake()
        {
            _sheepMovement = GetComponent<SheepMovement>();
            _range = GetComponent<AgroRange>();
            _rigidBody2D = GetComponent<Rigidbody2D>();
        }
        #endregion

        #region Behaviour Methods
        private void Wander()
        {
            _rigidBody2D.AddForce(Random.insideUnitCircle.normalized * _range.Size, ForceMode2D.Force);
        }

        private void Run()
        {

        }

        private void EatGrass()
        {

        }
        #endregion
    }
}