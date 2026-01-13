using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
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
            LootSpawner lootSpawner,
            ITimeService timeService,
            int startLevel = 1)
        {
            Configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
            AbilityUnlockLevel = abilityUnlockLevel;
            HeroCenter = heroCenter.ThrowIfNull();
            Animator = animator.ThrowIfNull();
            BattleMetrics = battleMetrics.ThrowIfNull();
            Hero = hero.ThrowIfNull();
            StartLevel = startLevel.ThrowIfNegative();
            LootSpawner = lootSpawner.ThrowIfNull();
            TimeService = timeService.ThrowIfNull();
        }

        public Transform HeroCenter { get; }

        public Transform Hero { get; }

        public Animator Animator { get; }

        public BattleMetrics BattleMetrics { get; }

        public int StartLevel { get; }

        public IReadOnlyDictionary<AbilityType, int> AbilityUnlockLevel { get; }

        public IReadOnlyDictionary<AbilityType, AbilityConfig> Configs { get; }

        public LootSpawner LootSpawner { get; }

        public ITimeService TimeService { get; }
    }
}
