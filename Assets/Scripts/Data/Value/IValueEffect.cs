using System;

namespace Assets.Scripts.Data.Value
{
    public interface IValueEffect
    {
        public event Action Changed;

        public int Priority { get; }

        public float Apply(float value);

        public void SetValue(float value);
    }
}
