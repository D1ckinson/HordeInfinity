using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using Random = UnityEngine.Random;

namespace Assets.Scripts.LevelUpSystem
{
    public class BuffUpgradeGenerator
    {
        private const char Plus = '+';
        private const char Minus = '-';

        private readonly BuffContainer _container;
        private readonly Dictionary<BuffType, BuffConfig> _configs;

        private List<BuffType> _availableBuffs;

        public BuffUpgradeGenerator(BuffContainer container, BuffConfig[] configs)
        {
            _container = container.ThrowIfNull();
            _configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);

            RefreshAvailableBuffs();
        }

        public bool CanGenerate => _availableBuffs.Count > Constants.Zero;

        public UpgradeOption Generate()
        {
            if (CanGenerate == false)
            {
                throw new InvalidOperationException();
            }

            int index = Random.Range(Constants.Zero, _availableBuffs.Count);

            BuffType type = _availableBuffs[index];
            _availableBuffs.RemoveAt(index);

            return CreateUpgradeOption(type);
        }

        public void RefreshAvailableBuffs()
        {
            _availableBuffs = Constants.GetEnums<BuffType>()
                .Except(_container.MaxedBuffs)
                .ToList();
        }

        private UpgradeOption CreateUpgradeOption(BuffType type)
        {
            BuffConfig config = _configs[type];

            int level = _container.GetBuffLevel(type);
            float stat = config.GetValue(level + Constants.One);

            string statDescription = config.IsMultiplier ? $"{stat}%" : stat.ToString();
            char sign = config.IsPositive ? Plus : Minus;

            List<string> statsDescription = new()
            {
                $"{UIText.BuffStatDescription[type]} {sign}{statDescription}",
            };

            return new(type, level, statsDescription, config.Icon, UIText.BuffName[type]);
        }
    }
}
