using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class SpeedBuff : Buff
    {
        private readonly IValueEffect _effect;

        public SpeedBuff(BuffData buffData)
            : base(
                  buffData.Configs[BuffType.SpeedBuff],
                  buffData.Hero,
                  buffData.StartLevel)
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
