using System;
using UnityEngine;

namespace Assets.Code.Data.SettingsStructures
{
    [Serializable]
    public struct CameraOffsetSettings
    {
        [Header("Offset Settings")]
        public Vector3 Horizontal;
        public Vector3 Vertical;

        [Header("Other Settings")]
        [Min(0f)] public float TransitionDuration;
    }
}
