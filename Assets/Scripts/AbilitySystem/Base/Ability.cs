using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Data.Base;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using static Assets.Scripts.AbilitySystem.Abilities.SwordStrike;

namespace Assets.Scripts.AbilitySystem.Base
{
    public abstract class Ability : IDisposable
    {
        private readonly AbilityConfig _config;
        private readonly IReadOnlyDictionary<AbilityType, int> _abilityUnlockLevel;
        private readonly BattleMetrics _battleMetrics;
        private readonly List<IEffect> _effects = new();

        protected Ability(
            AbilityConfig config,
            IReadOnlyDictionary<AbilityType, int> abilityUnlockLevel,
            BattleMetrics battleMetrics,
            int level = 1)
        {
            _config = config.ThrowIfNull();
            Level = level.ThrowIfZeroOrLess().ThrowIfMoreThan(_config.MaxLevel);
            _abilityUnlockLevel = abilityUnlockLevel.ThrowIfNull();
            _battleMetrics = battleMetrics.ThrowIfNull();

            BaseStats = _config.GetStats(Level);
            CurrentStats = new(BaseStats);
        }

        public AbilityStats CurrentStats { get; private set; }

        public AbilityStats BaseStats { get; private set; }

        public AbilityType Type => _config.Type;

        public int Level { get; private set; }

        public bool IsMaxed => Level >= _abilityUnlockLevel[_config.Type];

        public void Run()
        {
            TimerService.StartTimer(CurrentStats.Get(FloatStatType.Cooldown), Apply, this, true);
        }

        public void Stop()
        {
            TimerService.StopTimer(this, Apply);
        }

        public void LevelUp()
        {
            Level++;
            BaseStats = _config.GetStats(Level);
            CurrentStats = new AbilityStats(BaseStats);
            ModifyStats();

            TimerService.StartTimer(CurrentStats.Get(FloatStatType.Cooldown), Apply, this, true);
        }

        public void Dispose()
        {
            _effects.ForEach(effect => effect.ValueChanged -= ModifyStats);
            OnDispose();
        }

        public void AddEffect(IEffect effect)
        {
            effect.ThrowIfNull().ValueChanged += ModifyStats;

            _effects.Add(effect);
            ModifyStats();
        }

        public void AddEffect(List<IEffect> effects)
        {
            effects.ThrowIfNullOrEmpty()
                .ForEach(effect => effect.ValueChanged += ModifyStats);

            _effects.AddRange(effects);
            ModifyStats();
        }

        public void RemoveEffect(IEffect effect)
        {
            effect.ThrowIfNull().ValueChanged -= ModifyStats;

            _effects.Remove(effect);
            ModifyStats();
        }

        public static Ability Create(AbilityData abilityData)
        {
            return null;
        }

        protected void RecordHitResult(HitResult result)
        {
            _battleMetrics.Record(result, Type);
        }

        protected abstract void OnDispose();

        protected abstract void OnStatsUpdate();

        protected abstract void Apply();

        private void ModifyStats()
        {
            AbilityStats stats = new(BaseStats);

            _effects.OrderBy(effect => effect.Priority)
                .ForEach(effect => effect.Apply(stats));

            CurrentStats = stats;
            OnStatsUpdate();
        }
    }
}
