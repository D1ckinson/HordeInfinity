using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Core;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    public class BlackHole : Ability
    {
        private readonly BlackHoleProjectile _projectile;
        private readonly Transform _heroCenter;
        private readonly Pool<ParticleSystem> _effectPool;

        public BlackHole(AbilityData abilityData)
            : base(
                  abilityData.Configs[AbilityType.BlackHole],
                  abilityData.AbilityUnlockLevel,
                  abilityData.BattleMetrics,
                  abilityData.StartLevel)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.BlackHole];
            _heroCenter = abilityData.HeroCenter;
            _effectPool = new(() => config.Effect.Instantiate(), Constants.One);

            AudioSource sound = config.ProjectileSound.Instantiate();
            sound.GetComponentOrThrow<SoundPause>().Initialize(abilityData.TimeService);

            _projectile = config.ProjectilePrefab
                .GetComponentOrThrow<BlackHoleProjectile>()
                .Instantiate(false)
                .Initialize(config.DamageLayer, _effectPool, sound);

            _projectile.SetStats(
                CurrentStats.Get(FloatStatType.Damage),
                CurrentStats.Get(FloatStatType.Range),
                CurrentStats.Get(FloatStatType.PullForce));

            _projectile.Hit += RecordHitResult;
        }

        protected override void OnDispose()
        {
            _projectile.Hit -= RecordHitResult;
            _projectile.DestroyGameObject();
            _effectPool.DestroyAll();
        }

        protected override void Apply()
        {
            _projectile.Activate(_heroCenter.position);
        }

        protected override void OnStatsUpdate()
        {
            _projectile.SetStats(
                CurrentStats.Get(FloatStatType.Damage),
                CurrentStats.Get(FloatStatType.Range),
                CurrentStats.Get(FloatStatType.PullForce));
        }
    }
}
