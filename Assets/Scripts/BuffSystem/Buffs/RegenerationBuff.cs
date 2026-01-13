using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class RegenerationBuff : Buff
    {
        private readonly IValueEffect _effect;

        public RegenerationBuff(BuffData buffData)
            : base(
                  buffData.Configs[BuffType.RegenerationBuff],
                  buffData.Hero,
                  buffData.StartLevel)
        {
            _effect = new SumEffect(Value);
        }

        public override void Apply()
        {
            Hero.Health.Regenerator.AddEffect(_effect);
        }

        protected override void OnLevelUp()
        {
            _effect.SetValue(Value);
        }
    }
}
