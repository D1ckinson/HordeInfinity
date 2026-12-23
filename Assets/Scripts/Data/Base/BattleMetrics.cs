using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.Data.Base
{
    public class BattleMetrics
    {
        public Dictionary<AbilityType, int> DamageDealt = new();
        public Dictionary<AbilityType, int> KillCount = new();

        public BattleMetrics()
        {
            foreach (AbilityType type in Constants.GetEnums<AbilityType>())
            {
                DamageDealt.Add(type, 0);
                KillCount.Add(type, 0);
            }
        }

        public void Record(HitResult result, AbilityType type)
        {
            DamageDealt[type] += result.DealtDamage;

            if (result.IsKilled)
            {
                KillCount[type]++;
            }
        }
    }
}
