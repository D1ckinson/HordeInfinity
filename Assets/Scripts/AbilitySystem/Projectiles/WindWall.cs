using System;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Projectiles
{
    public class WindWall : MonoBehaviour
    {
        [SerializeField][Min(1f)] private float _speed = 10f;
        [SerializeField][Min(1f)] private float _lifeTime = 2f;
        [SerializeField][Min(1f)] private float _pushForce = 5f;
        [SerializeField] private AudioSource _sound;

        private EnemyRegistry _enemyRegistry;
        private float _damage;

        public event Action<HitResult> Hit;

        private void OnTriggerEnter(Collider other)
        {
            if (_enemyRegistry.IsEnemy(other, out EnemyComponents enemy))
            {
                HitResult result = enemy.Health.TakeDamage(_damage);
                Hit?.Invoke(result);

                enemy.Rigidbody.AddForce(transform.forward * _pushForce, ForceMode.Impulse);
            }
        }

        private void OnDisable()
        {
            TimerService.StopTimer(this, Disable);
            UpdateService.UnregisterUpdate(Move);
        }

        public WindWall Initialize(EnemyRegistry enemyRegistry)
        {
            _enemyRegistry = enemyRegistry.ThrowIfNull();

            return this;
        }

        public void SetDamage(float damage)
        {
            _damage = damage.ThrowIfNegative();
        }

        public void Launch()
        {
            _sound.PlayRandomPitch();

            TimerService.StartTimer(_lifeTime, Disable, this);
            UpdateService.RegisterUpdate(Move);
        }

        private void Move(float deltaTime)
        {
            transform.position += _speed * deltaTime * transform.forward;
        }

        private void Disable()
        {
            this.SetActive(false);
        }
    }
}
