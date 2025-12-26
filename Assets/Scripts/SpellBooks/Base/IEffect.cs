using Assets.Scripts.AbilitySystem.Base;
using System;

namespace Assets.Scripts.SpellBooks.Base
{
    public interface IEffect
    {
        public int Priority { get; }

        public event Action ValueChanged;

        public AbilityStats Apply(AbilityStats stats);

        public void ChangeValue(float value);
    }
}
