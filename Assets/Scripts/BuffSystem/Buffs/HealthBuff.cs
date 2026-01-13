using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.GeneralLogic;

namespace Assets.Scripts.BuffSystem.Buffs
{
    public class HealthBuff : Buff
    {
        public HealthBuff(BuffData buffData)
            : base(
                  buffData.Configs[BuffType.HealthBuff],
                  buffData.Hero,
                  buffData.StartLevel)
        {
        }

        public override void Apply()
        {
            Health health = Hero.Health;
            health.SetMaxValue(health.DefaultMaxValue + Value);
        }

        protected override void OnLevelUp()
        {
            Health health = Hero.Health;
            health.SetMaxValue(health.DefaultMaxValue + Value);
        }
    }
}
