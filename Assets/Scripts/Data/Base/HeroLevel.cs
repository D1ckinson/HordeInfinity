using System;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.Data.Base
{
    public class HeroLevel
    {
        private const float DefaultTransferValue = 30f;

        private readonly Func<int, int> _experienceFormula;

        private float _buffer;
        private float _transferValue = DefaultTransferValue;

        public HeroLevel(Func<int, int> experienceFormula)
        {
            _experienceFormula = experienceFormula.ThrowIfNull();
            LevelUpValue = _experienceFormula.Invoke(Level);
            CalculateTransferValue();
        }

        public event Action<int> LevelChanged;
        public event Action ValueChanged;

        public int Level { get; private set; } = 1;
        public float Value { get; private set; } = 0;
        public float LevelUpValue { get; private set; }
        public int LevelUpsCount { get; private set; } = 0;

        public void Add(float value)
        {
            _buffer += value.ThrowIfNegative();
        }

        public void Reset()
        {
            _buffer = 0f;
            Level = 1;
            Value = 0f;
            LevelUpValue = _experienceFormula.Invoke(Level);

            LevelChanged?.Invoke(Level);
            ValueChanged?.Invoke();
            LevelUpsCount = 0;
            CalculateTransferValue();
        }

        public void Transfer()
        {
            if (_buffer <= 1f)
            {
                return;
            }

            if (_buffer >= _transferValue)
            {
                _buffer -= _transferValue;
                Value += _transferValue;
            }
            else
            {
                Value += _buffer;
                _buffer -= _buffer;
            }

            ValueChanged?.Invoke();

            if (Value >= LevelUpValue)
            {
                LevelUp();
                LevelUpsCount++;
            }
        }

        public void DecreaseLevelUpsCount()
        {
            LevelUpsCount--;
        }

        private void LevelUp()
        {
            Value -= LevelUpValue;
            LevelUpValue = _experienceFormula.Invoke(Level);

            ValueChanged?.Invoke();

            Level++;
            LevelChanged?.Invoke(Level);
            CalculateTransferValue();
        }

        private void CalculateTransferValue()
        {
            _transferValue = DefaultTransferValue + (DefaultTransferValue * Level);
        }
    }
}
