using System;
using Assets.Scripts.Core;
using UnityEngine;

namespace Assets.Scripts.Data.SettingsStructures
{
    [Serializable]
    public struct SpawnTypeByTime
    {
        [field: SerializeField][field: Min(1f)] public int Time { get; private set; }

        [field: SerializeField] public CharacterType Type { get; private set; }
    }
}