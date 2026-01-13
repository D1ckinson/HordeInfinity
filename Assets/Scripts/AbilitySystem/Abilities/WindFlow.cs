using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    public class WindFlow : Ability
    {
        private readonly Pool<WindWall> _pool;
        private readonly Transform _hero;

        public WindFlow(AbilityData abilityData)
            : base(
                  abilityData.Configs[AbilityType.WindFlow],
                  abilityData.AbilityUnlockLevel,
                  abilityData.BattleMetrics,
                  abilityData.StartLevel)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.WindFlow];

            _hero = abilityData.Hero;
            _pool = new(CreateWindWall);

            WindWall CreateWindWall()
            {
                WindWall wall = config.ProjectilePrefab
                    .Instantiate()
                    .GetComponentOrThrow<WindWall>()
                    .Initialize(config.DamageLayer);

                wall.SetDamage(CurrentStats.Get(FloatStatType.Damage));
                wall.Hit += RecordHitResult;

                return wall;
            }
        }

        protected override void OnDispose()
        {
            _pool.ForEach(wall => wall.Hit -= RecordHitResult);
            _pool.DestroyAll();
        }

        protected override void Apply()
        {
            float angleStep = Constants.FullCircleDegrees / CurrentStats.Get(IntStatType.ProjectilesCount);

            for (int i = Constants.Zero; i < CurrentStats.Get(IntStatType.ProjectilesCount); i++)
            {
                WindWall wall = _pool.Get();

                float angle = i * angleStep;
                Vector3 direction = Quaternion.Euler(Constants.Zero, angle, Constants.Zero) * Vector3.forward;

                wall.transform.position = _hero.position;
                wall.transform.rotation = Quaternion.LookRotation(direction);

                wall.Launch();
            }
        }

        protected override void OnStatsUpdate()
        {
            _pool.ForEach(wall => wall.SetDamage(CurrentStats.Get(FloatStatType.Damage)));
        }
    }
}
