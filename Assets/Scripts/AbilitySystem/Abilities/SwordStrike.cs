using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    public class SwordStrike : Ability
    {
        private const int MaxTargetsCount = 50;

        private readonly ParticleSystem _swingEffect;
        private readonly LayerMask _damageLayer;
        private readonly Collider[] _colliders = new Collider[MaxTargetsCount];
        private readonly Transform _heroCenter;
        private readonly Animator _animator;
        private readonly AudioSource _audioSource;

        public SwordStrike(
            AbilityConfig config,
            Dictionary<AbilityType, int> abilityUnlockLevel,
            Transform heroCenter,
            Animator animator,
            BattleMetrics battleMetrics,
            int level = 1)
            : base(config, abilityUnlockLevel, battleMetrics, level)
        {
            _heroCenter = heroCenter.ThrowIfNull();
            _swingEffect = config.ThrowIfNull().Effect.Instantiate(_heroCenter);
            _damageLayer = config.DamageLayer;

            _swingEffect.SetShapeRadius(CurrentStats.Get(FloatStatType.Range));

            _animator = animator.ThrowIfNull();
            _audioSource = config.HitSound.Instantiate();
        }

        private SwordStrike(
            AbilityConfig config,
            IReadOnlyDictionary<AbilityType, int> abilityUnlockLevel,
            Transform heroCenter,
            Animator animator,
            BattleMetrics battleMetrics,
            int level = 1,
            int test = 1)
            : base(config, abilityUnlockLevel, battleMetrics, level)
        {
            _heroCenter = heroCenter.ThrowIfNull();
            _swingEffect = config.ThrowIfNull().Effect.Instantiate(_heroCenter);
            _damageLayer = config.DamageLayer;

            _swingEffect.SetShapeRadius(CurrentStats.Get(FloatStatType.Range));

            _animator = animator.ThrowIfNull();
            _audioSource = config.HitSound.Instantiate();
        }

        public static Ability Create(AbilityData abilityData)
        {
            abilityData.ThrowIfNull();

            return new SwordStrike(
                abilityData.GetConfig(AbilityType.SwordStrike),
                abilityData.AbilityUnlockLevel,
                abilityData.HeroCenter,
                abilityData.Animator,
                abilityData.BattleMetrics,
                abilityData.StartLevel,
                1);
        }

        public class AbilityData
        {
            private readonly Dictionary<AbilityType, AbilityConfig> _configs;

            public AbilityData(
                AbilityConfig[] configs,
                Dictionary<AbilityType, int> abilityUnlockLevel,
                Transform heroCenter,
                Animator animator,
                BattleMetrics battleMetrics,
                Transform hero,
                int startLevel = 1)
            {
                _configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
                AbilityUnlockLevel = abilityUnlockLevel;
                HeroCenter = heroCenter.ThrowIfNull();
                Animator = animator.ThrowIfNull();
                BattleMetrics = battleMetrics.ThrowIfNull();
                Hero = hero.ThrowIfNull();
                StartLevel = startLevel.ThrowIfNegative();
            }

            public Transform HeroCenter { get; }

            public Transform Hero { get; }

            public Animator Animator { get; }

            public BattleMetrics BattleMetrics { get; }

            public int StartLevel { get; }

            public IReadOnlyDictionary<AbilityType, int> AbilityUnlockLevel { get; }

            public AbilityConfig GetConfig(AbilityType type)
            {
                return _configs[type];
            }
        }

        protected override void OnDispose()
        {
            _swingEffect.DestroyGameObject();
            _audioSource.DestroyGameObject();
        }

        protected sealed override void Apply()
        {
            int count = Physics.OverlapSphereNonAlloc(
                _heroCenter.position,
                CurrentStats.Get(FloatStatType.Range),
                _colliders,
                _damageLayer);

            for (int i = Constants.Zero; i < count; i++)
            {
                Collider collider = _colliders[i];

                if (collider.TryGetComponent(out Health health))
                {
                    RecordHitResult(health.TakeDamage(CurrentStats.Get(FloatStatType.Damage)));
                }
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
