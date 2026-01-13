using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class KnowledgeBuff : Buff
    {
        private readonly IValueEffect _effect;

        public KnowledgeBuff(BuffData buffData)
            : base(
                  buffData.Configs[BuffType.KnowledgeBuff],
                  buffData.Hero,
                  buffData.StartLevel)
        {
            _effect = new MultiplyEffect(CalculateValue());
        }

        public override void Apply()
        {
            Hero.LootCollector.LootAffecter.Add(_effect, LootType.Experience);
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
