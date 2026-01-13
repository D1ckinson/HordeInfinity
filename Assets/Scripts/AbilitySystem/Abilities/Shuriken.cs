using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Interfaces;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    public class Shuriken : Ability
    {
        private readonly Transform _heroCenter;
        private readonly Pool<ShurikenProjectile> _projectilePool;
        private readonly Pool<AudioSource> _hitSoundPool;

        public Shuriken(AbilityData abilityData)
            : base(
                  abilityData.Configs[AbilityType.Shuriken],
                  abilityData.AbilityUnlockLevel,
                  abilityData.BattleMetrics,
                  abilityData.StartLevel)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.Shuriken];

            _heroCenter = abilityData.HeroCenter;
            _hitSoundPool = new(() => config.HitSound.Instantiate());
            _projectilePool = new(CreateShurikenProjectile);

            ShurikenProjectile CreateShurikenProjectile()
            {
                ITargetSelector targetSelector = new BounceTargetSelector(config.SearchRadius, config.DamageLayer);

                ShurikenProjectile projectile = config.ProjectilePrefab
                    .Instantiate(false)
                    .GetComponentOrThrow<ShurikenProjectile>()
                    .Initialize(targetSelector, _hitSoundPool, abilityData.TimeService);

                projectile.SetStats(CurrentStats.Get(FloatStatType.Damage), CurrentStats.Get(IntStatType.BouncesQuantity));
                projectile.Hit += RecordHitResult;

                return projectile;
            }
        }

        protected override void OnDispose()
        {
            _projectilePool.ForEach(projectile => projectile.Hit -= RecordHitResult);
            _projectilePool.DestroyAll();

            _hitSoundPool.DestroyAll();
        }

        protected override void Apply()
        {
            for (int i = Constants.Zero; i < CurrentStats.Get(IntStatType.ProjectilesCount); i++)
            {
                _projectilePool.Get().Launch(_heroCenter.position, Utilities.GenerateRandomDirection());
            }
        }

        protected override void OnStatsUpdate()
        {
            _projectilePool.ForEach(projectile =>
            projectile.SetStats(
                CurrentStats.Get(FloatStatType.Damage),
                CurrentStats.Get(IntStatType.BouncesQuantity)));
        }
    }
}
