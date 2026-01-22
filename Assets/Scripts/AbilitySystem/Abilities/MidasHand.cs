using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    [Preserve]
    public class MidasHand : Ability
    {
        private readonly Transform _heroCenter;
        private readonly AudioSource _hitSound;
        private readonly EnemyRegistry _enemyRegistry;
        private readonly Dictionary<LootType, LootDropAffect> _dropAffects = new();

        public MidasHand(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.MidasHand];

            _heroCenter = abilityData.HeroCenter;
            _enemyRegistry = abilityData.EnemyRegistry;

            _hitSound = config.HitSound.Instantiate(_heroCenter);
            _dropAffects.Add(LootType.Coin, default);
            OnStatsUpdate();
        }

        protected override void OnDispose()
        {
            _hitSound.DestroyGameObject();
        }

        protected override void Apply()
        {
            EnemyComponents enemy = _enemyRegistry.GetClosest(_heroCenter.position);

            if (enemy.IsNull())
            {
                return;
            }

            HitResult result = enemy.Health.TakeDamage(CurrentStats.Get(FloatStatType.Damage), _dropAffects);
            RecordHitResult(result);

            _hitSound.Play();
        }

        protected override void OnStatsUpdate()
        {
            _dropAffects[LootType.Coin] = new(
                LootType.Coin,
                CurrentStats.Get(FloatStatType.GoldPercent),
                Constants.Hundred);
        }
    }
}
