using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Base
{
    public class AbilityData
    {
        private readonly Dictionary<AbilityType, AbilityConfig> _configs;

        public AbilityData(
            AbilityConfig[] configs,
            Dictionary<AbilityType, int> abilityUnlockLevel,
            Transform heroCenter,
            Animator animator,
            BattleMetrics battleMetrics,
            Transform hero,
            int startLevel = 1)
        {
            _configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
            AbilityUnlockLevel = abilityUnlockLevel;
            HeroCenter = heroCenter.ThrowIfNull();
            Animator = animator.ThrowIfNull();
            BattleMetrics = battleMetrics.ThrowIfNull();
            Hero = hero.ThrowIfNull();
            StartLevel = startLevel.ThrowIfNegative();
        }

        public Transform HeroCenter { get; }

        public Transform Hero { get; }

        public Animator Animator { get; }

        public BattleMetrics BattleMetrics { get; }

        public int StartLevel { get; }

        public IReadOnlyDictionary<AbilityType, int> AbilityUnlockLevel { get; }

        public AbilityConfig GetConfig(AbilityType type)
        {
            return _configs[type];
        }
    }
}
