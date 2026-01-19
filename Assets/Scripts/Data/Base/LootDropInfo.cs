using System;
using Assets.Scripts.LootSystem;
using UnityEngine;

namespace Assets.Scripts.Data.Base
{
    [Serializable]
    public struct LootDropInfo
    {
        [field: SerializeField] public LootType Type { get; private set; }

        [field: SerializeField][field: Min(1)] public int Value { get; private set; }

        [field: SerializeField][field: Range(0f, 100f)] public float DropChance { get; private set; }
    }
}
