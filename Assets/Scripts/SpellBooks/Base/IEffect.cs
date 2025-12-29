using System;
using Assets.Scripts.AbilitySystem.Base;

namespace Assets.Scripts.SpellBooks.Base
{
    public interface IEffect
    {
        public event Action ValueChanged;

        public int Priority { get; }

        public AbilityStats Apply(AbilityStats stats);

        public void ChangeValue(float value);
    }
}
