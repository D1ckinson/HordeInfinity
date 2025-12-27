using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Data.Value;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class SpeedBuff : Buff
    {
        private readonly IValueEffect _effect;

        public SpeedBuff(BuffConfig config, HeroComponents hero, int level = 1)
            : base(config, hero, level)
        {
            _effect = new MultiplyEffect(CalculateValue());
        }

        public override void Apply()
        {
            Hero.Mover.Speed.AddEffect(_effect);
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
