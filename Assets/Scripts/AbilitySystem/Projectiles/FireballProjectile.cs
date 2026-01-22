using System;
using System.Collections.Generic;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Projectiles
{
    public class FireballProjectile : MonoBehaviour
    {
        [SerializeField][Min(1f)] private float _speed = 30f;
        [SerializeField][Min(1f)] private float _lifeTime = 3f;
        [SerializeField] private SoundPause _soundPause;

        private Pool<ParticleSystem> _explosionEffectPool;
        private Pool<AudioSource> _explosionSoundPool;
        private float _damage;
        private float _explosionRadius;
        private Vector3 _direction;
        private EnemyRegistry _enemyRegistry;

        public event Action<HitResult> Hit;

        private void OnTriggerEnter(Collider other)
        {
            if (_enemyRegistry.IsEnemy(other, out _))
            {
                Explode();
            }
        }

        private void OnDisable()
        {
            UpdateService.UnregisterUpdate(Move);
            TimerService.StopTimer(this, Explode);
        }

        public FireballProjectile Initialize(
            Pool<ParticleSystem> explosionEffectPool,
            Pool<AudioSource> explosionSoundPool,
            ITimeService timeService,
            EnemyRegistry enemyRegistry)
        {
            _explosionEffectPool = explosionEffectPool.ThrowIfNull();
            _explosionSoundPool = explosionSoundPool.ThrowIfNull();
            _soundPause.Initialize(timeService);
            _enemyRegistry = enemyRegistry.ThrowIfNull();

            return this;
        }

        public void SetStats(float damage, float explosionRadius)
        {
            _damage = damage.ThrowIfNegative();
            _explosionRadius = explosionRadius.ThrowIfNegative();
        }

        public void Fly(Vector3 from, Vector3 direction)
        {
            transform.position = from;
            _direction = direction.ThrowIfNotNormalize();

            UpdateService.RegisterUpdate(Move);
            TimerService.StartTimer(_lifeTime, Explode, this);
        }

        private void Move(float deltaTime)
        {
            transform.position += _speed * deltaTime * _direction;
        }

        private void Explode()
        {
            List<EnemyComponents> enemies = _enemyRegistry.GetInRadius(transform.position, _explosionRadius);

            foreach (EnemyComponents enemy in enemies)
            {
                HitResult result = enemy.Health.TakeDamage(_damage);
                Hit?.Invoke(result);
            }

            _explosionEffectPool.Get().PlayIn(transform.position);
            _explosionSoundPool.Get().PlayIn(transform.position);

            this.SetActive(false);
        }
    }
}
