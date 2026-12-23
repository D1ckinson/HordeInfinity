using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine.Scripting;

namespace Assets.Scripts.BuffSystem.Buffs
{
    [Preserve]
    public class CooldownBuff : Buff
    {
        private readonly IEffect _effect;

        public CooldownBuff(BuffData buffData)
            : base(buffData)
        {
            _effect = new MultiplyEffect(CalculateValue(), FloatStatType.Cooldown, 1);
        }

        public override void Apply()
        {
            Hero.AbilityContainer.AddEffect(_effect);
        }

        protected override void OnLevelUp()
        {
            _effect.ChangeValue(CalculateValue());
        }

        private float CalculateValue()
        {
            return (float)(1f - Constants.PercentToMultiplier(Value));
        }
    }
}
