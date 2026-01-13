using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class DamageBuff : Buff
    {
        private readonly IEffect _effect;

        public DamageBuff(BuffData buffData)
            : base(
                  buffData.Configs[BuffType.DamageBuff],
                  buffData.Hero,
                  buffData.StartLevel)
        {
            _effect = new MultiplyEffect(CalculateValue(), FloatStatType.Damage, Constants.Two);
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
            return (float)(Constants.One + Constants.PercentToMultiplier(Value));
        }
    }
}
