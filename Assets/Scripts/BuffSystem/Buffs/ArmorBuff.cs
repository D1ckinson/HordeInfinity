using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.Tools.Base;
using UnityEngine.Scripting;

namespace Assets.Scripts.BuffSystem.Buffs
{
    [Preserve]
    public class ArmorBuff : Buff
    {
        private readonly IValueEffect _effect;

        public ArmorBuff(BuffData buffData)
            : base(buffData)
        {
            _effect = new MultiplyEffect(CalculateValue());
        }

        public override void Apply()
        {
            Hero.Health.Resist.AddEffect(_effect);
        }

        protected override void OnLevelUp()
        {
            _effect.SetValue(CalculateValue());
        }

        private float CalculateValue()
        {
            return (float)(Constants.One - Constants.PercentToMultiplier(Value));
        }
    }
}
