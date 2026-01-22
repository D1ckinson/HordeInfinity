using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Base
{
    public class AbilityData
    {
        public AbilityData(
            AbilityConfig[] configs,
            Dictionary<AbilityType, int> abilityUnlockLevel,
            Transform heroCenter,
            Animator animator,
            BattleMetrics battleMetrics,
            Transform hero,
            ITimeService timeService,
            EnemyRegistry enemyRegistry,
            int startLevel = 1)
        {
            Configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
            AbilityUnlockLevel = abilityUnlockLevel;
            HeroCenter = heroCenter.ThrowIfNull();
            Animator = animator.ThrowIfNull();
            BattleMetrics = battleMetrics.ThrowIfNull();
            Hero = hero.ThrowIfNull();
            StartLevel = startLevel.ThrowIfNegative();
            TimeService = timeService.ThrowIfNull();
            EnemyRegistry = enemyRegistry.ThrowIfNull();
        }

        public Transform HeroCenter { get; }

        public Transform Hero { get; }

        public Animator Animator { get; }

        public BattleMetrics BattleMetrics { get; }

        public EnemyRegistry EnemyRegistry { get; }

        public int StartLevel { get; }

        public IReadOnlyDictionary<AbilityType, int> AbilityUnlockLevel { get; }

        public IReadOnlyDictionary<AbilityType, AbilityConfig> Configs { get; }

        public ITimeService TimeService { get; }
    }
}
