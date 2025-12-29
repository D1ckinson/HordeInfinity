using System;

namespace Assets.Scripts.Data.Value
{
    public interface IValueContainer
    {
        public event Action<ValueContainer> ValueChanged;

        public float DefaultValue { get; }

        public float Value { get; }

        public void AddEffect(IValueEffect effect);

        public void Decrease(float value);

        public void Increase(float value);

        public void RemoveEffect(IValueEffect effect);

        public void Reset();
    }
}
