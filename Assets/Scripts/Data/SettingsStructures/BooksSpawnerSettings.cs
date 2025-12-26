using System;
using UnityEngine;

namespace Assets.Scripts.Data.SettingsStructures
{
    [Serializable]
    public struct BooksSpawnerSettings
    {
        [Min(0.1f)] public float MinDelay;
        [Min(1f)] public float MaxDelay;
        [Min(1f)] public float Range;
    }
}
