using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using Random = UnityEngine.Random;

namespace Assets.Scripts.LevelUpSystem
{
    public class AbilityUpgradeGenerator
    {
        private readonly AbilityContainer _container;
        private readonly Dictionary<AbilityType, int> _abilityUnlockLevel;
        private readonly Dictionary<AbilityType, AbilityConfig> _configs;

        private List<AbilityType> _availableAbilities;

        public AbilityUpgradeGenerator(
            AbilityContainer container,
            Dictionary<AbilityType, int> abilityUnlockLevel,
            AbilityConfig[] configs)
        {
            _container = container.ThrowIfNull();
            _abilityUnlockLevel = abilityUnlockLevel.ThrowIfNullOrEmpty();
            _configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);

            RefreshAvailableAbilities();
        }

        public bool CanGenerate => _availableAbilities.Count > Constants.Zero;

        public UpgradeOption Generate()
        {
            if (CanGenerate == false)
            {
                throw new InvalidOperationException();
            }

            int index = Random.Range(Constants.Zero, _availableAbilities.Count);

            AbilityType abilityType = _availableAbilities[index];
            _availableAbilities.RemoveAt(index);

            return CreateUpgradeOption(abilityType);
        }

        public void RefreshAvailableAbilities()
        {
            _availableAbilities = Constants.GetEnums<AbilityType>()
                .Except(_abilityUnlockLevel.Where(pair => pair.Value == Constants.Zero).Select(pair => pair.Key))
                .Except(_container.MaxedAbilities)
                .ToList();
        }

        private UpgradeOption CreateUpgradeOption(AbilityType abilityType)
        {
            AbilityConfig config = _configs[abilityType];
            int level = _container.GetAbilityLevel(abilityType);
            AbilityStats nextStats = config.GetStats(level + Constants.One);

            List<string> statsDescription = level > Constants.Zero
                ? config.GetStats(level).GetStatsDifference(nextStats)
                : nextStats.GetStatsDescription();

            return new(abilityType, level, statsDescription, config.Icon, UIText.AbilityName[abilityType]);
        }
    }
}
