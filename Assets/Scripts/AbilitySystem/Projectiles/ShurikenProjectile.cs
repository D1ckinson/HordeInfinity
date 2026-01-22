using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Projectiles
{
    public class ShurikenProjectile : MonoBehaviour
    {
        private const float HitDistance = 1.5f;

        [SerializeField][Min(5f)] private float _speed = 40f;
        [SerializeField][Min(1f)] private float _lifeTime = 3f;
        [SerializeField] private SoundPause _soundPause;

        private float _damage;
        private int _maxBounces;
        private int _currentBounces;
        private Vector3 _moveDirection;
        private Pool<AudioSource> _hitSound;
        private EnemyComponents _target;
        private EnemyComponents _previousTarget;
        private EnemyRegistry _enemyRegistry;
        private float _lifeTimePassed;

        public event Action<HitResult> Hit;

        private bool HaveTarget => _target.IsNotNull() && _target.IsActive();

        private void OnTriggerEnter(Collider other)
        {
            if (_enemyRegistry.IsEnemy(other, out EnemyComponents enemy) == false
                || enemy == _previousTarget)
            {
                return;
            }

            ProcessHit(enemy);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            transform.position += _speed * deltaTime * _moveDirection;
            _lifeTimePassed += deltaTime;

            if (_lifeTimePassed >= _lifeTime)
            {
                this.SetActive(false);
            }

            if (HaveTarget)
            {
                float sqrDistance = transform.SqrDistanceTo(_target);

                if (sqrDistance <= HitDistance)
                {
                    ProcessHit(_target);
                }
            }
        }

        private void FixedUpdate()
        {
            if (HaveTarget == false)
            {
                return;
            }

            Vector3 distance = _target.transform.position - transform.position;
            distance.y = Constants.Zero;
            _moveDirection = distance.normalized;
        }


        public ShurikenProjectile Initialize(
            EnemyRegistry enemyRegistry,
            Pool<AudioSource> hitSound,
            ITimeService timeService)
        {
            _enemyRegistry = enemyRegistry.ThrowIfNull();
            _soundPause.Initialize(timeService);
            _hitSound = hitSound.ThrowIfNull();

            return this;
        }

        public void SetStats(float damage, int maxBounces)
        {
            _damage = damage.ThrowIfNegative();
            _maxBounces = maxBounces.ThrowIfNegative();
        }

        public void Launch(Vector3 from, Vector3 direction)
        {
            _moveDirection = direction.ThrowIfNotNormalize();
            transform.position = from;
            _currentBounces = Constants.Zero;
            _lifeTimePassed = Constants.Zero;

            _target = null;
            _previousTarget = null;

            this.SetActive(true);
        }

        private void ProcessHit(EnemyComponents enemy)
        {
            Damage(enemy.Health);

            _previousTarget = enemy;
            _currentBounces++;

            if (_currentBounces >= _maxBounces)
            {
                this.SetActive(false);

                return;
            }

            List<EnemyComponents> enemies = _enemyRegistry.GetClosest(transform.position, Constants.Two);
            enemies.Remove(_previousTarget);

            _target = enemies.FirstOrDefault();
            _lifeTimePassed = Constants.Zero;
        }

        private void Damage(Health health)
        {
            HitResult result = health.TakeDamage(_damage);
            Hit?.Invoke(result);

            _hitSound.Get(transform).PlayRandomPitch();
        }
    }
}
