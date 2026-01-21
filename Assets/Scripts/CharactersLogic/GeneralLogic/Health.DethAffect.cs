using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.CharactersLogic.GeneralLogic
{
    public readonly struct LootDropAffect
    {
        public readonly LootType LootType;
        public readonly float AdditionalChance;
        public readonly float AdditionalDropPercent;

        public LootDropAffect(LootType lootType, float additionalDropPercent, float additionalChance)
        {
            LootType = lootType;
            AdditionalDropPercent = additionalDropPercent.ThrowIfNegative();
            AdditionalChance = additionalChance.ThrowIfNegative();
        }
    }
}
