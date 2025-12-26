using Assets.Scripts.AbilitySystem.StatTypes;
using System;

namespace Assets.Scripts.AbilitySystem.Stats
{
    [Serializable]
    public struct BoolStat
    {
        public bool IsOn;
        public BoolStatType Type;
    }
}
