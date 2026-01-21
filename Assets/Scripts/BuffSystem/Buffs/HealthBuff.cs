using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using UnityEngine.Scripting;

namespace Assets.Scripts.BuffSystem.Buffs
{
    [Preserve]
    public class HealthBuff : Buff
    {
        public HealthBuff(BuffData buffData)
            : base(buffData)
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
