using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine.Scripting;

namespace Assets.Scripts.BuffSystem.Buffs
{
    [Preserve]
    public class ExtractionBuff : Buff
    {
        private readonly IValueEffect _effect;

        public ExtractionBuff(BuffData buffData)
            : base(buffData)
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
