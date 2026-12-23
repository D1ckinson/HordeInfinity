using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.Core
{
    public class SoundPause : MonoBehaviour
    {
        [field: SerializeField] private AudioSource[] _audioSources;

        private ITimeService _timeService;

        private void OnDestroy()
        {
            if (_timeService.IsNotNull())
            {
                _timeService.TimeChanged -= ToggleSource;
            }
        }

        public void Initialize(ITimeService timeService)
        {
            _timeService = timeService.ThrowIfNull();
            _timeService.TimeChanged += ToggleSource;
        }

        private void ToggleSource()
        {
            switch (Time.timeScale)
            {
                case 0f:
                    _audioSources.ForEach(source => source.Pause());
                    break;

                case 1f:
                    _audioSources.ForEach(source => source.UnPause());
                    break;

                default:
                    throw new NotImplementedException();
            }
        }
    }
}
