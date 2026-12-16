using PixelRPG.Gameplay.Movement.Mobs.Sheep;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixelRPG.Gameplay.Mobs.Sheep.AI
{
    [RequireComponent(typeof(SheepMovement))]
    public class SheepAI : MonoBehaviour
    {
        #region Private Fields
        private SheepMovement _sheepMovement;

        private AgroRange _range;

        private Rigidbody2D _rigidBody2D;



        [Header("Wandering")]
        [SerializeField] private float _minWanderTime = 2f;
        [SerializeField] private float _maxWanderTime = 3f;

        [Header("Idling")]
        [SerializeField] private float _minIdleTime = 1f;
        [SerializeField] private float _maxIdleTime = 4f;


        [SerializeField] private float _minEatGrassTime = 1f;
        [SerializeField] private float _maxEatGrassTime = 4f;

        private int _wanderCounts = 0;

        public event Action<bool> EatingGrass;

        public bool _eatingGrass = false;
        public bool IsEatingGrass => _eatingGrass;
        #endregion


        private float _timer;
        private bool _isWandering;
        #region Messages
        private void Awake()
        {
            _sheepMovement = GetComponent<SheepMovement>();
            _range = GetComponent<AgroRange>();
            _rigidBody2D = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            StartWandering();
        }


        private void FixedUpdate()
        {
            _timer -= Time.fixedDeltaTime;

            if (_timer > 0f)
                return;

            if (_eatingGrass)
            {
                _eatingGrass = false;
                EatingGrass?.Invoke(_eatingGrass);

                StartWandering();
                return;
            }

            if (_isWandering)
                StopWandering();
            else
                StartWandering();
        }
        #endregion

        #region Behaviour Methods



        private void StartWandering()
        {
            _eatingGrass = false;

            Vector2 direction = Random.insideUnitCircle.normalized;

            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            _sheepMovement.Move(direction);

            _isWandering = true;
            _timer = Random.Range(_minWanderTime, _maxWanderTime);
            _wanderCounts++;
        }
        private void StopWandering()
        {
            _sheepMovement.Move(Vector2.zero);

            _isWandering = false;
            _timer = Random.Range(_minIdleTime, _maxIdleTime);

            if (_wanderCounts == 2)
            {
                EatGrass();
            }
        }


        private void EatGrass()
        {
            _sheepMovement.Move(Vector2.zero);
            if (_rigidBody2D != null)
                _rigidBody2D.linearVelocity = Vector2.zero;

            _wanderCounts = 0;
            _eatingGrass = true;
            EatingGrass?.Invoke(true);

            _timer = Random.Range(_minEatGrassTime, _maxEatGrassTime);
        }
        #endregion
    }
}