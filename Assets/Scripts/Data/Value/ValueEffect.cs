using System;

namespace Assets.Scripts.Data.Value
{
    public abstract class ValueEffect : IValueEffect
    {
        protected ValueEffect(float value, int priority)
        {
            Value = value;
            Priority = priority;
        }

        public event Action Changed;

        public int Priority { get; }

        public float Value { get; private set; }

        public void SetValue(float value)
        {
            Value = value;
            Changed?.Invoke();
        }

        public abstract float Apply(float value);
    }
}
