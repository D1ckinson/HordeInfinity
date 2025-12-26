using Assets.Scripts.Core;
using System;
using UnityEngine;

namespace Assets.Scripts.Tools.Base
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
                case Constants.Zero:
                    _audioSources.ForEach(source => source.Pause());
                    break;

                case Constants.One:
                    _audioSources.ForEach(source => source.UnPause());
                    break;

                default:
                    throw new NotImplementedException();
            }
        }
    }
}
