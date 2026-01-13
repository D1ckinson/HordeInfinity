using System.Collections;
using System.Linq;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    public class IceStaff : Ability
    {
        private readonly WaitForSeconds _delay = new(0.2f);
        private readonly Pool<IceSpike> _projectilePool;
        private readonly Pool<AudioSource> _hitSoundPool;
        private readonly LayerMask _damageLayer;
        private readonly Transform _heroCenter;
        private readonly AudioSource _throwSound;
        private readonly Collider[] _colliders = new Collider[10];

        public IceStaff(AbilityData abilityData)
            : base(
                  abilityData.Configs[AbilityType.IceStaff],
                  abilityData.AbilityUnlockLevel,
                  abilityData.BattleMetrics,
                  abilityData.StartLevel)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.IceStaff];
            _heroCenter = abilityData.HeroCenter;
            _damageLayer = config.DamageLayer;

            _throwSound = config.ThrowSound.Instantiate(_heroCenter);
            _hitSoundPool = new(() => config.HitSound.Instantiate());
            _projectilePool = new(CreateIceSpike);

            IceSpike CreateIceSpike()
            {
                IceSpike spike = config.ProjectilePrefab
                    .Instantiate()
                    .GetComponentOrThrow<IceSpike>()
                    .Initialize(_damageLayer, _hitSoundPool);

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
                int count = Physics.OverlapSphereNonAlloc(
                    _heroCenter.position,
                    CurrentStats.Get(FloatStatType.Range),
                    _colliders,
                    _damageLayer);

                Vector3 direction;

                if (count == Constants.Zero)
                {
                    direction = Utilities.GenerateRandomDirection();
                }
                else
                {
                    Collider collider = _colliders
                        .Where(collider => collider.IsNotNull())
                        .OrderBy(collider => (collider.transform.position - _heroCenter.position).sqrMagnitude)
                        .First();

                    direction = (collider.transform.position - _heroCenter.position).normalized;
                }

                _projectilePool.Get().Fly(_heroCenter.position, direction);
                _throwSound.PlayRandomPitch();

                yield return _delay;
            }

            yield return null;
        }
    }
}
