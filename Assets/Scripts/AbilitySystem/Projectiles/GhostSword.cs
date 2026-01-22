using System;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Projectiles
{
    public class GhostSword : MonoBehaviour
    {
        [SerializeField] private Collider _collider;
        [SerializeField] private AudioSource _hitSound;
        [SerializeField][Min(1f)] private float _speed = 5f;
        [SerializeField][Min(1f)] private float _lifeTime = 3f;

        private float _damage;
        private bool _isPiercing;
        private EnemyRegistry _enemyRegistry;

        public event Action<HitResult> Hit;

        private void Awake()
        {
            _collider.isTrigger = true;
            _collider.enabled = false;
        }

        private void OnDestroy()
        {
            Stop();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_enemyRegistry.IsEnemy(other, out EnemyComponents enemy))
            {
                HitResult result = enemy.Health.TakeDamage(_damage);
                Hit?.Invoke(result);
                _hitSound.Play();

                if (_isPiercing == false)
                {
                    Stop();
                }
            }
        }

        public GhostSword Initialize(EnemyRegistry enemyRegistry)
        {
            _enemyRegistry = enemyRegistry.ThrowIfNull();

            return this;
        }

        public void SetStats(float damage, bool isPiercing)
        {
            _damage = damage.ThrowIfNegative();
            _isPiercing = isPiercing;
        }

        public void Launch()
        {
            _collider.enabled = true;
            transform.SetParent(null);

            UpdateService.RegisterUpdate(Fly);
            TimerService.StartTimer(_lifeTime, Stop, this);
        }

        private void Stop()
        {
            UpdateService.UnregisterUpdate(Fly);
            TimerService.StopTimer(this, Stop);

            _collider.enabled = false;
            this.SetActive(false);
        }

        private void Fly(float deltaTime)
        {
            transform.Translate(_speed * deltaTime * Vector3.forward);
        }
    }
}
