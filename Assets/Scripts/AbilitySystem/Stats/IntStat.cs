using Assets.Scripts.AbilitySystem.StatTypes;
using System;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Stats
{
    [Serializable]
    public struct IntStat
    {
        [Min(0)] public int Value;
        public IntStatType Type;
    }
}
