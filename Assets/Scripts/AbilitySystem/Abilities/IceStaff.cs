using System.Collections;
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
    public class IceStaff : Ability
    {
        private readonly WaitForSeconds _delay = new(0.2f);
        private readonly Pool<IceSpike> _projectilePool;
        private readonly Pool<AudioSource> _hitSoundPool;
        private readonly Transform _heroCenter;
        private readonly AudioSource _throwSound;
        private readonly EnemyRegistry _enemyRegistry;

        public IceStaff(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.IceStaff];
            _heroCenter = abilityData.HeroCenter;
            _enemyRegistry = abilityData.EnemyRegistry;

            _throwSound = config.ThrowSound.Instantiate(_heroCenter);
            _hitSoundPool = new(() => config.HitSound.Instantiate());
            _projectilePool = new(CreateIceSpike);

            IceSpike CreateIceSpike()
            {
                IceSpike spike = config.ProjectilePrefab
                    .Instantiate()
                    .GetComponentOrThrow<IceSpike>()
                    .Initialize(_enemyRegistry, _hitSoundPool);

                spike.SetDamage(CurrentStats.Get(FloatStatType.Damage));
                spike.Hit += RecordHitResult;

                return spike;
            }
        }

        protected override void OnDispose()
        {
            CoroutineService.StopAllCoroutines(this);

            _projectilePool.ForEach(spike => spike.Hit -= RecordHitResult);
            _projectilePool.DestroyAll();

            _hitSoundPool.DestroyAll();
            _throwSound.DestroyGameObject();
        }

        protected override void Apply()
        {
            CoroutineService.StartCoroutine(LaunchSpikes(), this);
        }

        protected override void OnStatsUpdate()
        {
            _projectilePool.ForEach(spike => spike.SetDamage(CurrentStats.Get(FloatStatType.Damage)));
        }

        private IEnumerator LaunchSpikes()
        {
            for (int i = Constants.Zero; i < CurrentStats.Get(IntStatType.ProjectilesCount); i++)
            {
                EnemyComponents enemy = _enemyRegistry.GetClosest(_heroCenter.position);

                Vector3 direction = enemy.IsNull()
                    ? Utilities.GenerateRandomDirection()
                    : _heroCenter.DirectionTo(enemy);

                _projectilePool.Get().Fly(_heroCenter.position, direction);
                _throwSound.PlayRandomPitch();

                yield return _delay;
            }

            yield return null;
        }
    }
}
