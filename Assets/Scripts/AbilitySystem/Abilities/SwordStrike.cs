using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    [Preserve]
    public class SwordStrike : Ability
    {
        private readonly ParticleSystem _swingEffect;
        private readonly Transform _heroCenter;
        private readonly Animator _animator;
        private readonly AudioSource _audioSource;
        private readonly EnemyRegistry _enemyRegistry;

        public SwordStrike(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.SwordStrike];

            _heroCenter = abilityData.HeroCenter;
            _animator = abilityData.Animator;
            _enemyRegistry = abilityData.EnemyRegistry;

            _swingEffect = config.Effect.Instantiate(_heroCenter);
            _audioSource = config.HitSound.Instantiate();

            _swingEffect.SetShapeRadius(CurrentStats.Get(FloatStatType.Range));
        }

        protected override void OnDispose()
        {
            _swingEffect.DestroyGameObject();
            _audioSource.DestroyGameObject();
        }

        protected sealed override void Apply()
        {
            List<EnemyComponents> enemies = _enemyRegistry.GetInRadius(
                _heroCenter.position,
                CurrentStats.Get(FloatStatType.Range));

            foreach (EnemyComponents enemy in enemies)
            {
                HitResult result = enemy.Health.TakeDamage(CurrentStats.Get(FloatStatType.Damage));
                RecordHitResult(result);
            }

            _swingEffect.Play();
            _animator.SetTrigger(AnimationParameters.IsAttacking);
            _audioSource.SetActive(true);
            _audioSource.transform.position = _heroCenter.position;
            _audioSource.PlayRandomPitch();
        }

        protected override void OnStatsUpdate()
        {
            _swingEffect.SetShapeRadius(CurrentStats.Get(FloatStatType.Range));
        }
    }
}
