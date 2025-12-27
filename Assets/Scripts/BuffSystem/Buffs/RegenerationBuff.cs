using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Data.Value;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class RegenerationBuff : Buff
    {
        private readonly IValueEffect _effect;

        public RegenerationBuff(BuffConfig config, HeroComponents hero, int level = 1)
            : base(config, hero, level)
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
