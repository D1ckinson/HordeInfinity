using Assets.Scripts.AbilitySystem.StatTypes;
using System;
using UnityEngine;

namespace Assets.Scripts.AbilitySystem.Stats
{
    [Serializable]
    public struct FloatStat
    {
        [Min(0f)] public float Value;
        public FloatStatType Type;
    }
}
