using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    public class GoblinAI : MonoBehaviour
    {
        #region Private Fields
        private GoblinMovement _goblinMovement;



        private Timer _timer;







        #endregion



        #region Messages
        private void Awake()
        {
            _goblinMovement = GetComponent<GoblinMovement>();
            _timer = GetComponent<Timer>();
        }

        private void Start()
        {
            _timer.StartTimer(2f);
        }

        private void OnEnable()
        {
            _timer.TimerEnd += StartWandering;
        }

        private void OnDisable()
        {
            _timer.TimerEnd -= StartWandering;
        }


        #endregion

        #region Behaviour Methods



        private void StartWandering()
        {

            Vector2 direction = Random.insideUnitCircle.normalized;

            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            _goblinMovement.Move(direction);

            _timer.StartTimer(Random.Range(2, 3f));
            _timer.TimerEnd -= StartWandering;
            _timer.TimerEnd += StopWandering;
        }

        private void StopWandering()
        {
            _goblinMovement.Move(Vector2.zero);

            _timer.StartTimer(Random.Range(2f, 3f));
            _timer.TimerEnd -= StopWandering;
            _timer.TimerEnd += StartWandering;
        }
        
        #endregion
    }
}