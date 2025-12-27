using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Data.Value;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class ExtractionBuff : Buff
    {
        private readonly IValueEffect _effect;

        public ExtractionBuff(BuffConfig config, HeroComponents hero, int level = 1)
            : base(config, hero, level)
        {
            _effect = new MultiplyEffect(CalculateValue());
        }

        public override void Apply()
        {
            Hero.LootCollector.LootAffecter.Add(_effect, LootType.Coin);
        }

        protected override void OnLevelUp()
        {
            _effect.SetValue(CalculateValue());
        }

        private float CalculateValue()
        {
            return (float)(Constants.One + Constants.PercentToMultiplier(Value));
        }
    }
}
