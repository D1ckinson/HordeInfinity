using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    [Preserve]
    public class Fireball : Ability
    {
        private readonly Transform _heroCenter;
        private readonly Pool<FireballProjectile> _projectilePool;
        private readonly Pool<ParticleSystem> _explosionEffectPool;
        private readonly Pool<AudioSource> _explosionSoundPool;
        private readonly AudioSource _throwSound;
        private readonly EnemyRegistry _enemyRegistry;

        public Fireball(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.Fireball];
            _heroCenter = abilityData.HeroCenter;
            _enemyRegistry = abilityData.EnemyRegistry;

            _throwSound = config.ThrowSound.Instantiate(_heroCenter);
            _explosionEffectPool = new(() => config.Effect.Instantiate(), Constants.One);
            _explosionSoundPool = new(() => config.HitSound.Instantiate(), Constants.One);
            _projectilePool = new(CreateProjectile, Constants.One);

            FireballProjectile CreateProjectile()
            {
                FireballProjectile projectile = config.ProjectilePrefab
                    .Instantiate()
                    .GetComponentOrThrow<FireballProjectile>()
                    .Initialize(
                    _explosionEffectPool,
                    _explosionSoundPool,
                    abilityData.TimeService,
                    abilityData.EnemyRegistry);

                projectile.SetStats(CurrentStats.Get(FloatStatType.Damage), CurrentStats.Get(FloatStatType.Range));
                projectile.Hit += RecordHitResult;

                return projectile;
            }
        }

        protected override void OnDispose()
        {
            _projectilePool.ForEach(projectile => projectile.Hit -= RecordHitResult);
            _projectilePool.DestroyAll();

            _explosionEffectPool.DestroyAll();
            _explosionSoundPool.DestroyAll();
            _throwSound.DestroyGameObject();
        }

        protected override void Apply()
        {
            EnemyComponents enemy = _enemyRegistry.GetClosest(_heroCenter.position);
            Vector3 direction;

            if (enemy.IsNull())
            {
                direction = Utilities.GenerateRandomDirection();
            }
            else
            {
                direction = enemy.transform.position - _heroCenter.transform.position;
                direction.y = _heroCenter.position.y;
                direction.Normalize();
            }

            _projectilePool.Get().Fly(_heroCenter.position, direction);
            _throwSound.Play();
        }

        protected override void OnStatsUpdate()
        {
            _projectilePool.ForEach(projectile =>
            projectile.SetStats(
                CurrentStats.Get(FloatStatType.Damage),
                CurrentStats.Get(FloatStatType.Range)));
        }
    }
}
