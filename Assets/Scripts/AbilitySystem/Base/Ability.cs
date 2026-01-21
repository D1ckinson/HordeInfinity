using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.Data.Base;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.AbilitySystem.Base
{
    public abstract class Ability : IDisposable
    {
        private readonly List<IEffect> _effects = new();
        private readonly AbilityData _abilityData;

        protected Ability(AbilityData abilityData)
        {
            _abilityData = abilityData.ThrowIfNull();

            Type = Constants.GetCoincidence<AbilityType>(GetType());
            Level = abilityData.StartLevel;

            BaseStats = _abilityData.Configs[Type].GetStats(Level);
            CurrentStats = new(BaseStats);
        }

        public AbilityStats CurrentStats { get; private set; }

        public AbilityStats BaseStats { get; private set; }

        public int Level { get; private set; }

        public AbilityType Type { get; }

        public bool IsMaxed => Level >= _abilityData.AbilityUnlockLevel[Type];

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
            BaseStats = _abilityData.Configs[Type].GetStats(Level);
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

        protected void RecordHitResult(HitResult result)
        {
            _abilityData.BattleMetrics.Record(result, Type);
        }

        protected abstract void OnDispose();

        protected abstract void Apply();

        protected abstract void OnStatsUpdate();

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
