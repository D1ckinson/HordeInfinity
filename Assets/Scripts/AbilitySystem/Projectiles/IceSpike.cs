using System;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Projectiles
{
    public class IceSpike : MonoBehaviour
    {
        [SerializeField][Min(0.5f)] private float _lifeTime = 3f;
        [SerializeField][Min(1f)] private float _speed = 30f;

        private Pool<AudioSource> _hitSoundPool;
        private EnemyRegistry _enemyRegistry;
        private float _damage;

        public event Action<HitResult> Hit;

        private void OnTriggerEnter(Collider other)
        {
            if (_enemyRegistry.IsEnemy(other, out EnemyComponents enemy) == false)
            {
                return;
            }

            HitResult result = enemy.Health.TakeDamage(_damage);
            Hit?.Invoke(result);

            _hitSoundPool.Get(transform).PlayRandomPitch();
            this.SetActive(false);
        }

        private void OnDisable()
        {
            Stop();
        }

        public IceSpike Initialize(EnemyRegistry enemyRegistry, Pool<AudioSource> hitSoundPool)
        {
            _enemyRegistry = enemyRegistry.ThrowIfNull();
            _hitSoundPool = hitSoundPool.ThrowIfNull();

            return this;
        }

        public void SetDamage(float damage)
        {
            _damage = damage.ThrowIfNegative();
        }

        public void Fly(Vector3 from, Vector3 direction)
        {
            direction.ThrowIfNotNormalize();

            transform.position = from;
            transform.rotation = Quaternion.LookRotation(new(direction.x, Constants.Zero, direction.z));

            UpdateService.RegisterUpdate(MoveForward);
            TimerService.StartTimer(_lifeTime, Stop, this);
        }

        private void Stop()
        {
            UpdateService.UnregisterUpdate(MoveForward);
            TimerService.StopTimer(this, Stop);

            this.SetActive(false);
        }

        private void MoveForward(float deltaTime)
        {
            transform.position += _speed * deltaTime * transform.forward;
        }
    }
}
