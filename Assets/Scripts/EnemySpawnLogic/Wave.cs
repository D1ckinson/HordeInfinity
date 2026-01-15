using System;
using System.Collections.Generic;
using Assets.Scripts.Core;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Assets.Scripts.EnemySpawnLogic
{
    [Serializable]
    public struct Wave
    {
        [SerializeField] private SerializedDictionary<CharacterType, int> _weight;

        public readonly IReadOnlyDictionary<CharacterType, int> Weight => _weight;

        [field: SerializeField][field: Min(1f)] public float Duration { get; private set; }
    }
}
