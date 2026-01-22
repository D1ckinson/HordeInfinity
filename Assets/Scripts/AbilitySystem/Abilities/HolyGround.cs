using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.Projectiles;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Tools.Base;
using UnityEngine.Scripting;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    [Preserve]
    public class HolyGround : Ability
    {
        private readonly HolyRune _holyRune;

        public HolyGround(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.HolyGround];

            _holyRune = config.ThrowIfNull()
                .ProjectilePrefab
                .GetComponentOrThrow<HolyRune>()
                .Instantiate()
                .Initialize(abilityData.EnemyRegistry, abilityData.Hero, abilityData.TimeService);

            _holyRune.SetStats(CurrentStats.Get(FloatStatType.Damage), CurrentStats.Get(FloatStatType.Range));
            _holyRune.Hit += RecordHitResult;
        }

        protected override void Apply()
        {
            _holyRune.DealDamage();
        }

        protected override void OnDispose()
        {
            _holyRune.Hit -= RecordHitResult;
            _holyRune.DestroyGameObject();
        }

        protected override void OnStatsUpdate()
        {
            _holyRune.SetStats(CurrentStats.Get(FloatStatType.Damage), CurrentStats.Get(FloatStatType.Range));
        }
    }
}
