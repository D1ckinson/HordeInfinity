using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;
using UnityEngine.Scripting;

namespace Assets.Scripts.BuffSystem.Buffs
{
    [Preserve]
    public class CollectionBuff : Buff
    {
        private readonly IValueEffect _effect;

        public CollectionBuff(BuffData buffData)
            : base(buffData)
        {
            _effect = new SumEffect(Value);
        }

        public override void Apply()
        {
            Hero.LootCollector.AttractionRadius.AddEffect(_effect);
        }

        protected override void OnLevelUp()
        {
            _effect.SetValue(Value);
        }
    }
}
