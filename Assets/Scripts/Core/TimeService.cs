using System;
using System.Collections;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.Core
{
    public class TimeService : ITimeService
    {
        private const float SlowdownDuration = 0.5f;
        private const float SpeedupDuration = 1f;

        private readonly float _originalFixedDeltaTime;

        public TimeService()
        {
            _originalFixedDeltaTime = Time.fixedDeltaTime;
        }

        public event Action TimeChanged;

        public event Action<bool> TimeChanging;

        public float TimeScale => Time.timeScale;

        public void Pause()
        {
            TimeChanging?.Invoke(false);
            CoroutineService.StopAllCoroutines(this);
            CoroutineService.StartCoroutine(SlowdownCoroutine(), this);
        }

        public void Continue()
        {
            TimeChanging?.Invoke(true);
            CoroutineService.StopAllCoroutines(this);
            CoroutineService.StartCoroutine(SpeedupCoroutine(), this);
        }

        private IEnumerator SlowdownCoroutine()
        {
            float elapsed = 0f;
            float startScale = Time.timeScale;

            while (elapsed < SlowdownDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = elapsed / SlowdownDuration;

                Time.timeScale = Mathf.Lerp(startScale, 0f, progress * progress);
                Time.fixedDeltaTime = _originalFixedDeltaTime * Time.timeScale;

                yield return null;
            }

            Time.timeScale = 0f;
            Time.fixedDeltaTime = 0f;
            TimeChanged?.Invoke();
        }

        private IEnumerator SpeedupCoroutine()
        {
            float elapsed = 0f;
            float startScale = Time.timeScale;

            while (elapsed < SpeedupDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = elapsed / SpeedupDuration;

                Time.timeScale = Mathf.Lerp(startScale, 1f, progress * progress);
                Time.fixedDeltaTime = _originalFixedDeltaTime * Time.timeScale;

                yield return null;
            }

            Time.timeScale = 1f;
            Time.fixedDeltaTime = _originalFixedDeltaTime;
            TimeChanged?.Invoke();
        }
    }
}
