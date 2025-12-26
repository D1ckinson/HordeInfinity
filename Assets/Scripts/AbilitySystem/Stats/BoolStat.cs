using System;
using Assets.Scripts.AbilitySystem.StatTypes;

namespace Assets.Scripts.AbilitySystem.Stats
{
    [Serializable]
    public struct BoolStat
    {
        public bool IsOn;
        public BoolStatType Type;
    }
}
